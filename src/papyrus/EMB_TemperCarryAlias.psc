Scriptname EMB_TemperCarryAlias extends ReferenceAlias
{Ember Smithing: a forge recipe consumes the item it starts from and creates a new one. This keeps the
starting item's improvement (item health from a grindstone or workbench) on the new item, and on weapons
its player-made enchantment too, so the steps stack in any order. Needs SKSE.

How: when the player sits at a forge, every Ember starting item the player carries exactly one of is read
(dropped and picked straight back up, or read where it is worn). When a forge recipe then creates a tier or
an engraving and its starting item is gone from the inventory, the reading is moved onto the new item and
marked spent. Recipes list only while the player carries at most one of the starting item and none of the
result, so the consumed and the created instance are never in doubt. Nothing is ever lowered.}

Weapon[] Property VanillaWeapons Auto
{The vanilla weapons, in generator order.}
Weapon[] Property TierWeapons Auto
{Heat-Tempered, Ember-Forged and Dragonfire of each vanilla weapon: TierWeapons[3 * w + tier].}
Armor[] Property VanillaArmors Auto
{The vanilla armor pieces, in generator order.}
Armor[] Property EngravedArmors Auto
{Ember, Hearth and Bellows engraving of each vanilla piece: EngravedArmors[3 * a + engraving].}
FormList Property CarryOutputs Auto
{Every item an Ember forge recipe creates (inventory event filter).}
Keyword[] Property ForgeKeywords Auto
{Furniture keywords of a forge.}
Keyword[] Property OtherStationKeywords Auto
{Furniture keywords of stations where nothing is carried (grindstone, workbench, smelter, ...).}
GlobalVariable Property AlwaysShowRecipes Auto
MiscObject Property ForgeLedger Auto

; ---- session ---------------------------------------------------------------------------------------------
Bool skseOk = False
Bool busy = False          ; one thread at a time reads or moves items
Bool snapped = False       ; the starting items were read for this forge visit
Bool sessionActive = False ; created items are being watched
Int stationKind = 0        ; furniture the player sat at: 0 unknown, 1 forge, 2 other station
Bool noticed = False       ; "carry only one" notice, at most once this visit

; ---- readings (one per item form; the guards keep each form to one instance) ----------------------------
Form[] eForm
Float[] eHealth
Int[] eState               ; 0 free, 1 ready, 2 spent
Float[] eCharge
Float[] eMaxCharge
Int[] eNum                 ; enchantment effects stored (0: not enchanted)
MagicEffect[] eFx0
MagicEffect[] eFx1
MagicEffect[] eFx2
MagicEffect[] eFx3
Float[] eMag0
Float[] eMag1
Float[] eMag2
Float[] eMag3
Int[] eArea0
Int[] eArea1
Int[] eArea2
Int[] eArea3
Int[] eDur0
Int[] eDur1
Int[] eDur2
Int[] eDur3

; ---- created items waiting to be handled ----------------------------------------------------------------
Form[] queue
Int queueCount = 0

; =========================================================================================================
Event OnInit()
	Setup()
EndEvent

Event OnPlayerLoadGame()
	Setup()
EndEvent

Function Setup()
	If !eForm
		eForm = new Form[128]
		eHealth = new Float[128]
		eState = new Int[128]
		eCharge = new Float[128]
		eMaxCharge = new Float[128]
		eNum = new Int[128]
		eFx0 = new MagicEffect[128]
		eFx1 = new MagicEffect[128]
		eFx2 = new MagicEffect[128]
		eFx3 = new MagicEffect[128]
		eMag0 = new Float[128]
		eMag1 = new Float[128]
		eMag2 = new Float[128]
		eMag3 = new Float[128]
		eArea0 = new Int[128]
		eArea1 = new Int[128]
		eArea2 = new Int[128]
		eArea3 = new Int[128]
		eDur0 = new Int[128]
		eDur1 = new Int[128]
		eDur2 = new Int[128]
		eDur3 = new Int[128]
		queue = new Form[128]
	EndIf
	; Nothing is in progress right after a load (a save can't be made at the forge menu).
	busy = False
	snapped = False
	sessionActive = False
	stationKind = 0
	noticed = False
	queueCount = 0
	ClearReadings()
	skseOk = SKSE.GetVersionRelease() > 0
	If !skseOk
		Debug.Notification("Ember Smithing needs SKSE: forged items won't keep their improvement.")
		Return
	EndIf
	RemoveAllInventoryEventFilters()
	AddInventoryEventFilter(CarryOutputs)
	UnregisterForAllMenus()
	RegisterForMenu("Crafting Menu")
EndFunction

; =========================================================================================================
; Forge visit
; =========================================================================================================
Event OnSit(ObjectReference akFurniture)
	If !skseOk
		Return
	EndIf
	stationKind = KindOf(akFurniture)
	If stationKind == 1
		BeginSession()
	EndIf
EndEvent

Event OnMenuOpen(String asMenuName)
	; Fallback only when we can confirm a forge. OnSit usually does that from the furniture
	; it was given. If it didn't fire, or the furniture had no recognised keyword (stationKind 0),
	; classify whatever the player is actually using (SKSE GetFurnitureReference) and only then
	; start a visit. Alchemy, enchanting, and anything we still can't name are left alone:
	; 0.1.1 behaviour, no items dropped at the wrong station.
	If asMenuName != "Crafting Menu" || !skseOk || stationKind == 2
		Return
	EndIf
	If stationKind != 1
		Actor player = GetActorReference()
		If player
			stationKind = KindOf(player.GetFurnitureReference())
		EndIf
	EndIf
	If stationKind == 1
		BeginSession()
	EndIf
EndEvent

Event OnMenuClose(String asMenuName)
	If asMenuName == "Crafting Menu"
		EndSession()
	EndIf
EndEvent

Event OnGetUp(ObjectReference akFurniture)
	If !UI.IsMenuOpen("Crafting Menu")
		EndSession()
	EndIf
EndEvent

Int Function KindOf(ObjectReference akFurniture)
	If !akFurniture
		Return 0
	EndIf
	Form base = akFurniture.GetBaseObject()
	If !base
		Return 0
	EndIf
	Int i = 0
	While i < ForgeKeywords.Length
		If base.HasKeyword(ForgeKeywords[i])
			Return 1
		EndIf
		i += 1
	EndWhile
	i = 0
	While i < OtherStationKeywords.Length
		If base.HasKeyword(OtherStationKeywords[i])
			Return 2
		EndIf
		i += 1
	EndWhile
	Return 0
EndFunction

Function BeginSession()
	If snapped
		Return
	EndIf
	snapped = True
	While busy
		Utility.WaitMenuMode(0.1)
	EndWhile
	busy = True
	ClearReadings()
	queueCount = 0
	noticed = False
	ReadAll()
	MaybeHint()
	; Start watching after the snapshot. AddItem(ref) is latent, so a late re-add
	; event can still arrive after this; the source-count and spent-state guards
	; keep that harmless. See OnItemAdded.
	sessionActive = True
	busy = False
	Pump()
EndFunction

Function EndSession()
	If !snapped && !sessionActive
		stationKind = 0
		Return
	EndIf
	; OnMenuClose and OnGetUp can both call this for one visit: the first has not yet
	; cleared snapped during the wait below, so the second may also enter. Pump is safe
	; either way (busy, or an empty queue if the first call already finished).
	; Wait for late craft events, then handle them and stop watching. An event later
	; than 0.5 s after the menu closes is ignored (sessionActive is already false) and
	; keeps 0.1.1 behaviour; it never duplicates a carry.
	Utility.WaitMenuMode(0.5)
	sessionActive = False
	While busy
		Utility.WaitMenuMode(0.1)
	EndWhile
	Pump()
	snapped = False
	stationKind = 0
	noticed = False
EndFunction

; =========================================================================================================
; Reading the starting items
; =========================================================================================================
Function ReadAll()
	Actor player = GetActorReference()
	Int i = 0
	While i < VanillaWeapons.Length
		ReadOne(player, VanillaWeapons[i])
		i += 1
	EndWhile
	i = 0
	While i < TierWeapons.Length
		If i % 3 != 2 ; Dragonfire starts nothing
			ReadOne(player, TierWeapons[i])
		EndIf
		i += 1
	EndWhile
	i = 0
	While i < VanillaArmors.Length
		ReadOne(player, VanillaArmors[i])
		i += 1
	EndWhile
EndFunction

; One notice per forge visit, and only if a forge recipe is actually hidden by the
; one-of-each guards: more than one of the starting item, or already carrying what
; that recipe makes. A hidden recipe has no in-game text of its own.
Function MaybeHint()
	If noticed
		Return
	EndIf
	Actor player = GetActorReference()
	If !player
		Return
	EndIf
	Int i = 0
	While i < TierWeapons.Length
		Form source
		If i % 3 == 0
			source = VanillaWeapons[i / 3]
		Else
			source = TierWeapons[i - 1]
		EndIf
		If HintIfBlocked(player, source, TierWeapons[i])
			Return
		EndIf
		i += 1
	EndWhile
	i = 0
	While i < EngravedArmors.Length
		If HintIfBlocked(player, VanillaArmors[i / 3], EngravedArmors[i])
			Return
		EndIf
		i += 1
	EndWhile
EndFunction

Bool Function HintIfBlocked(Actor player, Form source, Form output)
	Int nSource = player.GetItemCount(source)
	If nSource > 1
		Debug.Notification("Ember Smithing: carry only one " + source.GetName() + " to forge it.")
		noticed = True
		Return True
	EndIf
	If nSource >= 1 && player.GetItemCount(output) >= 1
		Debug.Notification("Ember Smithing: put away your " + output.GetName() + " to forge another.")
		noticed = True
		Return True
	EndIf
	Return False
EndFunction

; Reads the one instance of akItem the player carries.
Function ReadOne(Actor player, Form akItem)
	Int n = player.GetItemCount(akItem)
	If n != 1
		Return
	EndIf
	Float health = 1.0
	Float charge = 0.0
	Float maxCharge = 0.0
	Enchantment ench = None
	Armor asArmor = akItem as Armor
	If player.IsEquipped(akItem)
		Int hand = 1
		Int mask = 0
		If asArmor
			hand = 0
			mask = asArmor.GetSlotMask()
		ElseIf player.GetEquippedWeapon(True) == akItem as Weapon
			hand = 0
		EndIf
		health = WornObject.GetItemHealthPercent(player, hand, mask)
		If !asArmor
			ench = WornObject.GetEnchantment(player, hand, mask)
			If ench
				maxCharge = WornObject.GetItemMaxCharge(player, hand, mask)
				If hand == 1
					charge = player.GetActorValue("RightItemCharge")
				Else
					charge = player.GetActorValue("LeftItemCharge")
				EndIf
			EndIf
		EndIf
	Else
		ObjectReference ref = player.DropObject(akItem, 1)
		If !ref
			Return
		EndIf
		health = ref.GetItemHealthPercent()
		If !asArmor
			ench = ref.GetEnchantment()
			If ench
				maxCharge = ref.GetItemMaxCharge()
				charge = ref.GetItemCharge()
			EndIf
		EndIf
		player.AddItem(ref, 1, True)
	EndIf
	If health > 1.0001 || ench
		Int e = Store(akItem, health, charge, maxCharge)
		If e >= 0 && ench
			StoreEnchantment(e, ench)
		EndIf
	EndIf
EndFunction

; =========================================================================================================
; Created items
; =========================================================================================================
Event OnItemAdded(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akSourceContainer)
	; A crafted item arrives with no container and no reference. A dropped, non-persistent
	; ref re-added with AddItem(ref) can look the same, so ReadAll's own re-adds of
	; Heat-Tempered and Ember-Forged weapons (they are both starting items and CarryOutputs)
	; would be queued if we were already watching. Watching starts after ReadAll, which
	; ignores most of those re-adds, but AddItem(ref) is latent: an event from the last
	; re-add can still arrive afterwards. The source-count and spent-state guards keep
	; that harmless (the starting item is still in the inventory). A real craft during
	; ReadAll is missed and keeps 0.1.1 behaviour.
	If !sessionActive || akSourceContainer || akItemReference
		Return
	EndIf
	If queueCount < 128
		queue[queueCount] = akBaseItem
		queueCount += 1
	EndIf
	Pump()
EndEvent

Function Pump()
	If busy
		Return
	EndIf
	busy = True
	Actor player = GetActorReference()
	While queueCount > 0
		; Lowest stage first, so a tier made from a tier made in the same visit sees its reading.
		Int best = 0
		Int bestStage = 99
		Int i = 0
		While i < queueCount
			Int s = StageOf(queue[i])
			If s < bestStage
				best = i
				bestStage = s
			EndIf
			i += 1
		EndWhile
		Form created = queue[best]
		i = best
		While i < queueCount - 1
			queue[i] = queue[i + 1]
			i += 1
		EndWhile
		queueCount -= 1
		queue[queueCount] = None
		Carry(player, created)
	EndWhile
	busy = False
EndFunction

Int Function StageOf(Form akItem)
	Int i = TierWeapons.Find(akItem as Weapon)
	If i >= 0
		Return i % 3
	EndIf
	Return 0
EndFunction

Function Carry(Actor player, Form created)
	Form source = None
	Bool isWeapon = False
	Int i = TierWeapons.Find(created as Weapon)
	If i >= 0
		isWeapon = True
		If i % 3 == 0
			source = VanillaWeapons[i / 3]
		Else
			source = TierWeapons[i - 1]
		EndIf
	Else
		Int j = EngravedArmors.Find(created as Armor)
		If j < 0
			Return
		EndIf
		source = VanillaArmors[j / 3]
	EndIf

	Int e = FindReady(source)
	If e < 0
		Return ; plain starting item: nothing to carry
	EndIf
	If player.GetItemCount(source) != 0
		Return ; the starting item is still here, so this item wasn't made from it
	EndIf
	eState[e] = 2 ; spent: a reading moves exactly once

	Int n = player.GetItemCount(created)
	If n > 1
		; Can't happen through the recipes (they need none of the result). Don't guess an instance.
		Debug.Notification("Ember Smithing: carry only one " + created.GetName() + " so its improvement can be kept.")
		Return
	EndIf
	; The reading now belongs to the created item, in case the next tier is forged from it.
	Int k = Store(created, eHealth[e], eCharge[e], eMaxCharge[e])
	If k >= 0 && isWeapon
		CopyEnchantment(e, k)
	EndIf
	If n == 0
		Return ; already forged into the next tier: its reading carries on from k
	EndIf
	ObjectReference ref = player.DropObject(created, 1)
	If !ref
		Return
	EndIf
	If eHealth[e] > ref.GetItemHealthPercent()
		ref.SetItemHealthPercent(eHealth[e])
	EndIf
	If isWeapon && eNum[e] > 0 && !ref.GetEnchantment()
		Enchant(ref, e)
	EndIf
	player.AddItem(ref, 1, True)
EndFunction

; =========================================================================================================
; Readings
; =========================================================================================================
Function ClearReadings()
	Int i = 0
	While i < 128
		eForm[i] = None
		eState[i] = 0
		eNum[i] = 0
		i += 1
	EndWhile
EndFunction

Int Function FindReady(Form akItem)
	Int i = 0
	While i < 128
		If eState[i] == 1 && eForm[i] == akItem
			Return i
		EndIf
		i += 1
	EndWhile
	Return -1
EndFunction

Int Function Store(Form akItem, Float health, Float charge, Float maxCharge)
	Int i = 0
	While i < 128
		If eState[i] == 1 && eForm[i] == akItem
			eState[i] = 2 ; an older reading of the same form is replaced
		EndIf
		i += 1
	EndWhile
	i = 0
	While i < 128 && eState[i] != 0
		i += 1
	EndWhile
	If i >= 128
		Return -1
	EndIf
	eForm[i] = akItem
	eHealth[i] = health
	eCharge[i] = charge
	eMaxCharge[i] = maxCharge
	eNum[i] = 0
	eState[i] = 1
	Return i
EndFunction

Function StoreEnchantment(Int e, Enchantment ench)
	Int n = ench.GetNumEffects()
	If n < 1 || n > 4
		Return ; more than 4 effects can't be stored; the enchantment isn't carried
	EndIf
	eNum[e] = n
	Int k = 0
	While k < n
		SetEffect(e, k, ench.GetNthEffectMagicEffect(k), ench.GetNthEffectMagnitude(k), ench.GetNthEffectArea(k), ench.GetNthEffectDuration(k))
		k += 1
	EndWhile
EndFunction

Function CopyEnchantment(Int fromE, Int toE)
	eNum[toE] = eNum[fromE]
	Int k = 0
	While k < eNum[fromE]
		SetEffect(toE, k, FxAt(fromE, k), MagAt(fromE, k), AreaAt(fromE, k), DurAt(fromE, k))
		k += 1
	EndWhile
EndFunction

Function SetEffect(Int e, Int k, MagicEffect fx, Float mag, Int area, Int dur)
	If k == 0
		eFx0[e] = fx
		eMag0[e] = mag
		eArea0[e] = area
		eDur0[e] = dur
	ElseIf k == 1
		eFx1[e] = fx
		eMag1[e] = mag
		eArea1[e] = area
		eDur1[e] = dur
	ElseIf k == 2
		eFx2[e] = fx
		eMag2[e] = mag
		eArea2[e] = area
		eDur2[e] = dur
	Else
		eFx3[e] = fx
		eMag3[e] = mag
		eArea3[e] = area
		eDur3[e] = dur
	EndIf
EndFunction

MagicEffect Function FxAt(Int e, Int k)
	If k == 0
		Return eFx0[e]
	ElseIf k == 1
		Return eFx1[e]
	ElseIf k == 2
		Return eFx2[e]
	EndIf
	Return eFx3[e]
EndFunction

Float Function MagAt(Int e, Int k)
	If k == 0
		Return eMag0[e]
	ElseIf k == 1
		Return eMag1[e]
	ElseIf k == 2
		Return eMag2[e]
	EndIf
	Return eMag3[e]
EndFunction

Int Function AreaAt(Int e, Int k)
	If k == 0
		Return eArea0[e]
	ElseIf k == 1
		Return eArea1[e]
	ElseIf k == 2
		Return eArea2[e]
	EndIf
	Return eArea3[e]
EndFunction

Int Function DurAt(Int e, Int k)
	If k == 0
		Return eDur0[e]
	ElseIf k == 1
		Return eDur1[e]
	ElseIf k == 2
		Return eDur2[e]
	EndIf
	Return eDur3[e]
EndFunction

; Re-creates the stored player-made enchantment on ref as a new enchantment of its own (the consumed
; item's enchantment record goes away with it, so it is not shared).
Function Enchant(ObjectReference ref, Int e)
	Int n = eNum[e]
	MagicEffect[] fx
	Float[] mag
	Int[] area
	Int[] dur
	If n == 1
		fx = new MagicEffect[1]
		mag = new Float[1]
		area = new Int[1]
		dur = new Int[1]
	ElseIf n == 2
		fx = new MagicEffect[2]
		mag = new Float[2]
		area = new Int[2]
		dur = new Int[2]
	ElseIf n == 3
		fx = new MagicEffect[3]
		mag = new Float[3]
		area = new Int[3]
		dur = new Int[3]
	Else
		fx = new MagicEffect[4]
		mag = new Float[4]
		area = new Int[4]
		dur = new Int[4]
	EndIf
	Int k = 0
	While k < n
		fx[k] = FxAt(e, k)
		If !fx[k]
			Return ; an effect went missing: leave the item unenchanted rather than half-built
		EndIf
		mag[k] = MagAt(e, k)
		area[k] = AreaAt(e, k)
		dur[k] = DurAt(e, k)
		k += 1
	EndWhile
	If eMaxCharge[e] <= 0.0
		Return
	EndIf
	ref.CreateEnchantment(eMaxCharge[e], fx, mag, area, dur)
	ref.SetItemCharge(eCharge[e])
EndFunction

# SKSE declaration stubs (Ember Smithing only)

Clean-room declarations of the SKSE64 Papyrus functions `EMB_TemperCarryAlias.psc` uses, written from
SKSE's public script API (signatures only, no SKSE or Bethesda code). They are kept here rather than in
`tools/modkit/papyrus-stubs/` on purpose: the other Blackshield mods promise "no SKSE", and their builds
must keep failing if one of them calls an SKSE function by accident.

`build.sh` merges them over the modkit stubs into `build/papyrus-headers/`: a file whose script also exists
in `tools/modkit/papyrus-stubs/` (Alias, Armor, Enchantment, Form, ObjectReference) has its lines after the
`Scriptname` line appended to that stub; the others (SKSE, UI, WornObject) are copied as they are.

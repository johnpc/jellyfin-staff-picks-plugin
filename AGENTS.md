# Staff Picks: notes for agents

- One job: decorate `IUserViewManager`. `GetLatestItems` for a pick's view returns the collection's
  items; `GetUserViews` appends a `UserView` per standalone pick (id = collection id, so browse and
  images hit the real box set) and renames a mapped library via `FolderCopy` (never mutate the
  cached folder). Everything else passes through. Keep it that small.
- `PickResolver` is pure and fully tested. Jellyfin-coupled code lives in `LibraryChildrenSource`
  and `StaffPicksRegistrator`, both `[ExcludeFromCodeCoverage]`; keep logic out of them.
- Config ids are strings (XML config, mixed Guid formats from the dashboard). Compare via
  `PluginConfiguration.FindPick`, never string equality.
- Default config must stay empty: installing the plugin must change nothing.
- Build against the exact Jellyfin version the target server runs (`Jellyfin.Controller` /
  `Jellyfin.Model` NuGet, `targetAbi` in `build.yaml`). The decorator constructs the server's own
  `UserViewManager` through DI, so an ABI drift shows up as a startup failure, not a compile error.
- Quality gates (all in CI): `dotnet format --verify-no-changes`, strict build, 80% coverage,
  `scripts/check-crap.sh` ≤ 15, `scripts/check-line-count.sh 250`.
- Release: push to `main`. The workflow tags the next `0.0.0.N`, builds, zips, updates
  `manifest.json` and commits it. Never edit `manifest.json` by hand.

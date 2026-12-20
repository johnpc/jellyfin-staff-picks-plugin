# Jellyfin Plugin: Staff Picks

Replace any library's **Latest** home row with a collection of your choosing. On every client.

Every Jellyfin client (web, Android TV, iOS, Roku, third-party apps) builds the *Latest Movies* /
*Latest Shows* / *Latest Music* rows on its home screen by asking the server the same question:
"what's latest in this library?". Staff Picks answers that question for the libraries you choose
with the contents of a collection instead. Clients don't know the difference, so there is nothing
to install on the client, no browser JavaScript injection, and no placeholder library to create.

Install it and nothing changes. In the plugin dashboard, map a library to a collection and that
library's Latest row shows the collection. Clear the mapping and the row goes back to normal.
Changes apply immediately, no restart.

## Why

Collections are the easiest way to curate in Jellyfin, and plugins like
[Smart Collections](https://github.com/johnpc/jellyfin-plugin-smart-collections) and
[Collection Import](https://github.com/lostb1t/jellyfin-plugin-collection-import) keep them fresh
automatically. But a collection lives behind a click. Staff Picks puts one on the front page: a
Christmas movies collection in December, a Trending collection all year, a "watch next" list for
the family.

## How it works

Jellyfin's Latest Media endpoint delegates to the server's `IUserViewManager`. Plugin service
registration runs after the server's own, so Staff Picks wraps that service in a decorator. Every
call passes straight through except `GetLatestItems` for a mapped library, which returns the
collection's items (filtered to what the requesting user may see) in the order you chose:

| Order | Meaning |
|---|---|
| Collection order | As the collection lists them |
| Shuffle on every visit | A fresh random order each time the home screen loads |
| Recently added first | What Latest normally shows, restricted to the collection |
| Newest release first | By premiere date; undated items last |

The plugin honors the per-user "hide played items from Latest" setting, the client's item limit and
any item-type filter the client sends. If a mapped collection is deleted, the row falls back to the
normal Latest behavior and a warning is logged.

## Limits

- The row keeps its usual title ("Latest Movies"). The title is assembled client-side from the
  library name and no server plugin can change it.
- One pick per library. The row replaces Latest; it does not add a second row.
- Needs Jellyfin 12.4 or newer. Because the plugin wraps a server service, a future Jellyfin major
  may require a plugin update.

## Install

1. Dashboard → Plugins → Repositories → add
   `https://raw.githubusercontent.com/johnpc/jellyfin-staff-picks-plugin/main/manifest.json`
2. Install **Staff Picks** from the catalog and restart Jellyfin.
3. Dashboard → Plugins → Staff Picks: pick a collection for any library and save.

## Development

```bash
dotnet build jellyfin-staff-picks-plugin.sln -c Release /p:TreatWarningsAsErrors=true
dotnet test Jellyfin.Plugin.StaffPicks.Tests
dotnet format jellyfin-staff-picks-plugin.sln --verify-no-changes
```

CI gates every PR on formatting, a strict build, 80% line coverage, CRAP ≤ 15 and a 250-line file
cap. Pushing to `main` builds, tags, releases and updates `manifest.json` automatically.

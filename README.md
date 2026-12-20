# Jellyfin Plugin: Staff Picks

Replace any library's **Latest** home row with a collection of your choosing. On every client.

Every Jellyfin client (web, Android TV, iOS, Roku, third-party apps) builds the *Latest Movies* /
*Latest Shows* / *Latest Music* rows on its home screen by asking the server the same question:
"what's latest in this library?". Staff Picks answers that question for the libraries you choose
with the contents of a collection instead. Clients don't know the difference, so there is nothing
to install on the client, no browser JavaScript injection, and no placeholder library to create.

Install it and nothing changes. In the plugin dashboard, add a row for a collection and name it,
and every client shows "Recently Added in Staff Picks" (or whatever you called it) on the home
screen. Remove it and the row goes away. Changes apply immediately, no restart.

Two modes:

- **Rows of their own** (recommended): the plugin adds a view with your name that stands for the
  collection, before your libraries by default (a setting flips it to after) so its row and tile
  come first. Its Latest row is the collection, it wears the collection's artwork, and opening it
  browses the collection. Your real libraries keep their own rows. The view also shows up as a My
  Media tile and in the sidebar, like any library. Clients cannot show the row without the tile:
  hiding the view under Home settings removes the row as well. Every user gets the view; users
  who can't see the collection don't.
- **Replace a library's row**: swap an existing library's Latest row for a collection instead.
  Optionally rename it, which renames that library everywhere clients show it while the pick is
  active.

## Why

Collections are the easiest way to curate in Jellyfin, and plugins like
[Smart Collections](https://github.com/johnpc/jellyfin-plugin-smart-collections) and
[Collection Import](https://github.com/lostb1t/jellyfin-plugin-collection-import) keep them fresh
automatically. But a collection lives behind a click. Staff Picks puts one on the front page: a
Christmas movies collection in December, a Trending collection all year, a "watch next" list for
the family.

## How it works

Clients build their home rows from two server calls: the user's views (one "Recently Added in X"
row per view, named after the view) and Latest Media per view. Both delegate to the server's
`IUserViewManager`. Plugin service registration runs after the server's own, so Staff Picks wraps
that service in a decorator. `GetUserViews` appends one view per standalone pick, carrying the
collection's id so browsing and images resolve to the real collection, with a library type
inferred from its members. `GetLatestItems` for a pick's view returns the collection's items
(filtered to what the requesting user may see) in the order you chose:

| Order | Meaning |
|---|---|
| Collection order | As the collection lists them |
| Shuffle on every visit | A fresh random order each time the home screen loads |
| Recently added first | What Latest normally shows, restricted to the collection |
| Newest release first | By premiere date; undated items last |

Each pick chooses whether to show watched items (default: yes, a picks row is a recommendation)
or to honor the user's "hide played items in Recently Added" setting like a normal Latest row. The
client's item limit and any item-type filter it sends are always honored. If a mapped collection is deleted, the row falls back to the
normal Latest behavior and a warning is logged.

## Limits

- The "Recently Added in" prefix is the client's own string; the plugin controls only the name
  after it.
- A standalone view cannot be made row-only. Clients build tiles, sidebar entries and rows from
  the same views response, and the only server-side hide (`MyMediaExcludes`) removes all three.
- Client library pages assume a real library behind a view. Browsing and Latest work against a
  collection; tabs like Genres or Suggestions may come up empty.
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

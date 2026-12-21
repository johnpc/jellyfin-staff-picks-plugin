# Jellyfin Plugin: Staff Picks

Put a collection on the home screen of every Jellyfin client as its own row:
**"Recently Added in Staff Picks"**, or whatever you name it. No client changes, no browser
scripts, no placeholder library.

Every Jellyfin client (web, Android TV, iOS, Roku, third-party apps) builds its home screen from
two server calls: the user's views, which become the library tiles and one "Recently Added in …"
row each, and "what's latest in this view?" per view. Staff Picks answers both for a collection
you choose. From the client's point of view a new view simply exists, so it renders the row, the
tile and the heading exactly as it would for a library.

Install it and nothing changes. In the plugin dashboard, add a row, pick a collection, name it,
save. Every client shows it on the next home load. Remove it and it's gone. No restart.

## What you get

- **A row named by you.** The client prints "Recently Added in {your name}". The prefix is the
  client's own wording; the name is yours.
- **Live contents.** The row reads the collection on every request, so collections that maintain
  themselves (Collection Import from an MDBList list, Smart Collections from tags) keep the row
  fresh with no extra work.
- **Per-user visibility.** Each user sees only items they may see. Users who can't see the
  collection at all don't get the view.
- **Order**: collection order, shuffle on every visit, recently added first, or newest release
  first.
- **Watched items**: shown by default (a picks row is a recommendation, not a what's-new list), or
  hide them like a normal Latest row when the user has "hide played items in Recently Added" on.
- **Position**: before your libraries (default) or after them. Clients lay out tiles, sidebar
  entries and Recently Added rows in one order, so this moves all three together.
- **A tile and a sidebar entry** with the collection's artwork. Opening it browses the collection.

### The other mode: replace a library's row

You can instead swap an existing library's Latest row for a collection, optionally renaming it.
The rename applies everywhere clients show that library while the pick is active, so this is the
right choice only when you really want "Movies" to become something else for a while.

## Example: a Christmas row

1. Make a collection. Collection Import pointed at
   `https://mdblist.com/lists/hdlists/christmas-movies` gives a quality-ranked list of Christmas
   films and only adds the ones you own.
2. Dashboard → Plugins → Staff Picks → **Add a row**, choose the collection, name it
   "Staff Picks (Merry Christmas!)", save.
3. Every client now shows "Recently Added in Staff Picks (Merry Christmas!)" on the home screen.

To make it the very first thing users see, two per-user Jellyfin settings help (Settings → Home
in the web client, or set them for everyone through the API):

- Put the **Recently Added** section first and **My Media** last.
- Untick libraries nobody needs in Recently Added (Music, Books) so the block is short.

## How it works

Plugin service registration runs after the server registers its own services, so Staff Picks
replaces the server's `IUserViewManager` with a decorator around the real one. `GetUserViews`
adds one view per pick: a `UserView` carrying the collection's id (so browsing and images resolve
to the real collection) and a library type inferred from its members. `GetLatestItems` for that
view returns the collection's members, filtered to the requesting user, in your chosen order,
honoring the client's item limit and any type filter. Everything else passes through unchanged.
A renamed library is a shallow copy of the cached folder, never the cached object itself. If a
pick's collection is deleted, the view disappears and library rows fall back to normal Latest.

## Limits

- The "Recently Added in" prefix is the client's string. Only the name after it is yours.
- A pick's view can't be row-only. Clients build tiles, sidebar entries and rows from the same
  views response, and the only server-side hide (`MyMediaExcludes`) removes all three.
- Row order inside the Recently Added block is the view order; it can't differ from the tiles.
- Client library pages assume a real library behind a view. Browsing and Latest work against a
  collection; tabs like Genres or Suggestions may be empty.
- Needs Jellyfin 12.4 or newer. The plugin wraps a server service, so a future Jellyfin major may
  need a plugin update before it loads.

## Install

1. Dashboard → Plugins → Repositories → add
   `https://raw.githubusercontent.com/johnpc/jellyfin-staff-picks-plugin/main/manifest.json`
2. Install **Staff Picks** from the catalog and restart Jellyfin.
3. Dashboard → Plugins → Staff Picks → Add a row.

## Development

```bash
dotnet build jellyfin-staff-picks-plugin.sln -c Release /p:TreatWarningsAsErrors=true
dotnet test Jellyfin.Plugin.StaffPicks.Tests
dotnet format jellyfin-staff-picks-plugin.sln --verify-no-changes
```

CI gates every PR on formatting, a strict build, 80% line coverage, CRAP ≤ 15 and a 250-line file
cap. Pushing to `main` builds, tags the next version, publishes a GitHub release, verifies the
published zip's checksum and commits the updated `manifest.json`.

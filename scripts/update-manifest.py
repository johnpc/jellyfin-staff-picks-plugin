#!/usr/bin/env python3
"""Prepend a new release entry to manifest.json in the repo checkout.

Git is the source of truth for the accumulated version history: this script
never fetches the previous manifest over the network. targetAbi is read from
build.yaml (single source of truth). Existing entries are never rewritten;
the new entry wins only over a same-version duplicate.
"""
import argparse
import datetime
import json
import re
import sys

MANIFEST = "manifest.json"
BUILD_YAML = "build.yaml"
REPO_URL = "https://github.com/johnpc/jellyfin-staff-picks-plugin"

EMPTY_PLUGIN = {
    "guid": "37fa54ba-4761-47a1-b417-3a94a67f42dd",
    "name": "Staff Picks",
    "overview": "Replace any library's Latest home row with a collection of your choosing, on every client.",
    "description": "Staff Picks lets a Jellyfin admin swap the 'Latest <Library>' home-screen row for the contents of a collection (for example a Christmas movies collection in December). It works by answering the server's own Latest Media query, so every client that shows that row (web, Android TV, iOS, Roku, third-party apps) shows the picks with no client changes, no browser injection, and no placeholder libraries. Installing the plugin changes nothing until a library is mapped in the dashboard; unmapped libraries keep their normal Latest row.",
    "owner": "johnpc",
    "category": "General",
    "versions": [],
}


def read_target_abi():
    with open(BUILD_YAML) as f:
        match = re.search(r'^targetAbi:\s*"([^"]+)"', f.read(), re.MULTILINE)
    if not match:
        sys.exit(f"ERROR: could not read targetAbi from {BUILD_YAML}")
    return match.group(1)


def load_manifest():
    try:
        with open(MANIFEST) as f:
            data = json.load(f)
    except FileNotFoundError:
        print(f"WARNING: {MANIFEST} not found in the checkout — starting with an "
              "EMPTY version history. If this is not the first release ever, "
              "the accumulated history has been lost; investigate before shipping.",
              file=sys.stderr)
        return [dict(EMPTY_PLUGIN)]
    except json.JSONDecodeError as e:
        sys.exit(f"ERROR: {MANIFEST} exists but is not valid JSON ({e}). "
                 "Refusing to overwrite it — fix the manifest on main first.")
    return data


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--version", required=True, help="release tag, e.g. 0.0.0.18")
    parser.add_argument("--checksum", required=True, help="md5 of the built zip")
    args = parser.parse_args()

    data = load_manifest()
    plugin = data[0]
    new_entry = {
        "version": args.version,
        "changelog": f"{REPO_URL}/releases/tag/{args.version}",
        "targetAbi": read_target_abi(),
        "sourceUrl": f"{REPO_URL}/releases/download/{args.version}/"
                     f"jellyfin-staff-picks-plugin-{args.version}.zip",
        "checksum": args.checksum,
        "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
    }
    kept = [v for v in plugin.get("versions", []) if v["version"] != args.version]
    plugin["versions"] = sorted(
        [new_entry] + kept,
        key=lambda v: tuple(int(p) for p in v["version"].split(".")),
        reverse=True,
    )

    with open(MANIFEST, "w") as f:
        json.dump(data, f, indent=2)
        f.write("\n")
    print(f"manifest updated: {len(plugin['versions'])} versions, "
          f"newest {plugin['versions'][0]['version']} (targetAbi {new_entry['targetAbi']})")


if __name__ == "__main__":
    main()

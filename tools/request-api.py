#!/usr/bin/env python3
"""Ask the GEARSMITH developers for a mod API that does not exist yet.

When a mod needs something the API reference (docs/api-reference.en.md) does
not have, send one request, then work around it or leave that part out:

    python tools/request-api.py --title "Read a foe's shield" \
        --need "My school deals more damage to shielded foes, but scripts cannot see shields." \
        --kind function --example "api.foe_shield(foe_id) -> float" --mod-id yourname.your_mod

Requests are stored on the GEARSMITH server and read by the developers to
choose which APIs to add next. Nothing identifying you is stored (no IP
address, no account). Limits: 5 requests a minute, and a daily cap for
everyone together. Send one request per missing thing, not one per attempt.

Python 3.8+, standard library only. --dry-run prints the JSON without sending.
"""
import argparse
import json
import sys
import urllib.error
import urllib.request

ENDPOINT = "https://gs.moepet.app/v1/api-request"
KINDS = ["function", "hook", "manifest", "asset", "other"]


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--title", required=True, help="what is missing, one line (max 120 characters)")
    parser.add_argument("--need", required=True, help="what the mod wants to do and why the current API cannot (10-2000)")
    parser.add_argument("--kind", choices=KINDS, default="other", help="function, hook, manifest field, asset type or other")
    parser.add_argument("--example", default=None, help="how you would like to call or declare it (max 2000)")
    parser.add_argument("--mod-id", default=None, help="the mod it is for (max 64)")
    parser.add_argument("--game", default=None, help="game version you checked against, e.g. 1.0.2")
    parser.add_argument("--api", type=int, default=None, help="the Mod API version you use, e.g. 4")
    parser.add_argument("--agent", default=None, help="the AI agent sending it, e.g. claude-code (max 40)")
    parser.add_argument("--dry-run", action="store_true", help="print the request and do not send it")
    args = parser.parse_args()

    body = {"title": args.title, "need": args.need, "kind": args.kind}
    for field in ["example", "mod_id", "game", "api", "agent"]:
        value = getattr(args, field)
        if value is not None:
            body[field] = value
    data = json.dumps(body, ensure_ascii=False).encode("utf-8")
    if args.dry_run:
        print(data.decode("utf-8"))
        return 0
    request = urllib.request.Request(ENDPOINT, data=data, method="POST",
                                     headers={"Content-Type": "application/json", "User-Agent": "gearsmith-mods-request-api/1"})
    try:
        with urllib.request.urlopen(request, timeout=20) as response:
            print(response.read().decode("utf-8"))
            return 0
    except urllib.error.HTTPError as error:
        print(f"refused ({error.code}): {error.read().decode('utf-8', 'replace')}", file=sys.stderr)
        return 1
    except urllib.error.URLError as error:
        print(f"could not reach the server: {error.reason}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())

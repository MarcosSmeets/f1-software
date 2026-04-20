#!/usr/bin/env python3
"""Fail if AeroLab.Analysis or AeroLab.Compliance Cobertura line-rate is below threshold."""
import argparse
import sys
import xml.etree.ElementTree as ET

DEFAULT_MIN = 0.80
TARGETS = ("AeroLab.Analysis", "AeroLab.Compliance")


def local_name(tag: str) -> str:
    return tag.split("}")[-1] if "}" in tag else tag


def main() -> int:
    p = argparse.ArgumentParser()
    p.add_argument("cobertura_xml", help="Path to coverage.cobertura.xml")
    p.add_argument("--min", type=float, default=DEFAULT_MIN, dest="minimum")
    args = p.parse_args()

    tree = ET.parse(args.cobertura_xml)
    root = tree.getroot()
    rates: dict[str, float] = {}
    for el in root.iter():
        if local_name(el.tag) != "package":
            continue
        name = el.get("name")
        lr = el.get("line-rate")
        if name and lr:
            rates[name] = float(lr)

    failed = False
    for tgt in TARGETS:
        rate = rates.get(tgt)
        if rate is None:
            print(f"[coverage-gate] MISSING package '{tgt}' in Cobertura file.", file=sys.stderr)
            failed = True
            continue
        pct = rate * 100
        ok = rate + 1e-9 >= args.minimum
        status = "OK" if ok else "FAIL"
        print(f"[coverage-gate] {tgt}: {pct:.2f}% line-rate (min {args.minimum * 100:.0f}%) [{status}]")
        if not ok:
            failed = True

    if failed:
        print("[coverage-gate] Coverage gate failed.", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())

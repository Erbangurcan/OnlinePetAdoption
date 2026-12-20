"""Measure draft NFR-01 against a local OnlinePetAdoption test instance."""

import argparse
import csv
import sys
from http.client import HTTPConnection, HTTPException
from time import perf_counter_ns


def measure(port):
    # Use a fresh loopback connection for each request, without redirects or retries.
    connection = HTTPConnection("127.0.0.1", port, timeout=5)
    start = perf_counter_ns()
    try:
        connection.request("GET", "/")
        response = connection.getresponse()
        body = response.read()
        elapsed = perf_counter_ns() - start
        result = str(response.status)
        if response.status == 200 and b'id="catalog-title"' not in body:
            result = "invalid_catalog"
    except (OSError, HTTPException) as error:
        elapsed = perf_counter_ns() - start
        result = type(error).__name__
    finally:
        connection.close()
    return result, elapsed


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--port", type=int, default=5088)
    parser.add_argument("--output", default="catalog-results.csv")
    args = parser.parse_args()
    passed = 0
    with open(args.output, "w", encoding="utf-8", newline="") as output:
        rows = csv.writer(output, lineterminator="\n")
        rows.writerow(["request", "result", "elapsed_ms", "passed"])
        for number in range(1, 101):
            result, ns = measure(args.port)
            ok = result == "200" and ns <= 2_000_000_000
            passed += ok
            rows.writerow([number, result, f"{ns / 1_000_000:.6f}", int(ok)])
    print(f"NFR-01: {passed}/100 passed (minimum 95)")
    return 0 if passed >= 95 else 1


if __name__ == "__main__":
    sys.exit(main())

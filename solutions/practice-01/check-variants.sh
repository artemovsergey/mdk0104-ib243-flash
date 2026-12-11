#!/usr/bin/env bash
set -euo pipefail

while read -r days rate surcharge expected; do
    actual=$(dotnet run --project src/RentalApp --no-build -- \
        "$days" "$rate" "$surcharge")
    if [ "$actual" != "OK $expected" ]; then
        echo "FAIL $days $rate $surcharge: $actual"
        exit 1
    fi
    printf '%-3s %-9s %-4s -> %s\n' \
        "$days" "$rate" "$surcharge" "$actual"
done <<'DATA'
4 250.00 5 1050.00
2 4500.00 5 9450.00
12 45.50 0 546.00
7 89.99 15 724.42
1 12999.99 20 15599.99
4 1250.50 12.5 5627.25
5 640.00 7 3424.00
25 380.40 10 10461.00
9 275.00 0 2475.00
3 99.99 33 398.96
2 3499.00 25 8747.50
6 780.25 15 5383.73
10 59.90 5 628.95
1 24999.00 30 32498.70
8 420.75 20 4039.20
DATA

#!/usr/bin/env bash
# Exercises the running application: indicative price, create quote, bind policy, cancel policy.
set -euo pipefail
U=http://localhost:5080
J='{"driverAge":40,"postcode":"CF10 1AA","vehicleGroup":10,"annualMileage":8000,"paymentFrequency":"Annual"}'
echo -n "Indicative premium: "; curl -sf -X POST $U/api/quotes/indicative -H 'Content-Type: application/json' -d "$J"; echo
Q=$(curl -sf -X POST $U/api/quotes -H 'X-Agent: demo' -H 'Content-Type: application/json' -d "$J")
echo "Quote: $Q"
ID=$(echo "$Q" | sed -E 's/.*"quoteId":([0-9]+).*/\1/')
P=$(curl -sf -X POST $U/Policy/Bind -d "quoteId=$ID" | grep -o 'Policy [0-9]* starts[^<]*')
echo "$P"
PID=$(echo "$P" | awk '{print $2}')
curl -sf -X POST $U/Policy/Cancel -d "policyId=$PID" | grep -o 'Refund:[^<]*' | sed 's/&#xA3;/£/'

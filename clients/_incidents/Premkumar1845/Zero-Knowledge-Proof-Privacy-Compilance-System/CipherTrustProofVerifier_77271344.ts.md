# Generator crash: CipherTrustProofVerifier_77271344 (TypeScript)

- **Repo**: [Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System](https://github.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/HEAD/contracts/arc56/CipherTrustProofVerifier.arc56.json](https://raw.githubusercontent.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/HEAD/contracts/arc56/CipherTrustProofVerifier.arc56.json)
- **Detected**: 2026-12-17T12:25:34.146725+00:00
- **Generator package**: `@algorandfoundation/algokit-client-generator@6.0.2`

## Reproduce

```bash
npx --yes @algorandfoundation/algokit-client-generator generate \
  -a <(curl -sL https://raw.githubusercontent.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/HEAD/contracts/arc56/CipherTrustProofVerifier.arc56.json) -o client.generated.ts
```

## Error

```
algokit-client-generator exited with code 1
--- stdout ---
Reading application.json file from path /home/runner/work/ARC56Registry/ARC56Registry/clients/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/arc56/CipherTrustProofVerifier_77271344.arc56.json

--- stderr ---
file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/util/boom.mjs:2
    throw new Error(reason);
          ^

Error: Could not parse /home/runner/work/ARC56Registry/ARC56Registry/clients/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/arc56/CipherTrustProofVerifier_77271344.arc56.json as ARC-56.
0: instance.compilerInfo.compiler is not one of enum values: algod,puya
1: instance.methods[0] requires property "actions"
2: instance.methods[1] requires property "actions"
3: instance.methods[2] requires property "actions"
4: instance.methods[3] requires property "actions"
5: instance.methods[4] requires property "actions"
6: instance.methods[5] requires property "actions"
7: instance.methods[6] requires property "actions"
8: instance.methods[7] requires property "actions"
9: instance.networks.testnet requires property "appID"
10: instance.networks.mainnet requires property "appID"
11: instance.sourceInfo.approval requires property "pcOffsetMethod"
12: instance.sourceInfo.clear requires property "pcOffsetMethod"
13: instance.state.keys.box.proof_results requires property "key"
14: instance.state.keys.box.proof_orgs requires property "key"
15: instance.state requires property "maps"

    at boom (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/util/boom.mjs:2:11)
    at validateApplicationJson (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/schema/load.mjs:38:9)
    at loadApplicationJson (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/schema/load.mjs:19:12)
    at async generateClientCommand (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/cli.mjs:57:18)
    at async Command.<anonymous> (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/cli.mjs:24:9)

Node.js v20.20.2

```

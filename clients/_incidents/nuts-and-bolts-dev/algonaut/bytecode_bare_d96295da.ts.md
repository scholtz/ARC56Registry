# Generator crash: bytecode_bare_d96295da (TypeScript)

- **Repo**: [nuts-and-bolts-dev/algonaut](https://github.com/nuts-and-bolts-dev/algonaut)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/tests/fixtures/bytecode_bare.arc56.json](https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/tests/fixtures/bytecode_bare.arc56.json)
- **Detected**: 2027-01-02T13:03:35.687151+00:00
- **Generator package**: `@algorandfoundation/algokit-client-generator@6.0.2`

## Reproduce

```bash
npx --yes @algorandfoundation/algokit-client-generator generate \
  -a <(curl -sL https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/tests/fixtures/bytecode_bare.arc56.json) -o client.generated.ts
```

## Error

```
algokit-client-generator exited with code 1
--- stdout ---
Reading application.json file from path /home/runner/work/ARC56Registry/ARC56Registry/clients/nuts-and-bolts-dev/algonaut/arc56/bytecode_bare_d96295da.arc56.json

--- stderr ---
file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/util/boom.mjs:2
    throw new Error(reason);
          ^

Error: Could not parse /home/runner/work/ARC56Registry/ARC56Registry/clients/nuts-and-bolts-dev/algonaut/arc56/bytecode_bare_d96295da.arc56.json as ARC-56.
0: instance.methods[0] requires property "actions"

    at boom (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/util/boom.mjs:2:11)
    at validateApplicationJson (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/schema/load.mjs:38:9)
    at loadApplicationJson (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/schema/load.mjs:19:12)
    at async generateClientCommand (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/cli.mjs:57:18)
    at async Command.<anonymous> (file:///home/runner/.npm/_npx/7807033c42655689/node_modules/@algorandfoundation/algokit-client-generator/cli.mjs:24:9)

Node.js v20.20.2

```

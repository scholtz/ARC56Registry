# Generator crash: full_857dd1d5

- **Repo**: [nuts-and-bolts-dev/algonaut](https://github.com/nuts-and-bolts-dev/algonaut)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/algonaut_abi_model/tests/fixtures/full.arc56.json](https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/algonaut_abi_model/tests/fixtures/full.arc56.json)
- **Namespace used**: `Arc56.Generated.nuts_and_bolts_dev.algonaut.full_857dd1d5`
- **Detected**: 2027-01-02T12:50:53.945431+00:00
- **Generator image**: `scholtz2/dotnet-avm-generated-client@sha256:23f962c15728699da4c86c52c95d65d4bca48d37e1e21665a2d9d2d181121ddf`

## Reproduce

```bash
docker run --rm -v "$(pwd):/app/out" scholtz2/dotnet-avm-generated-client:latest \
  dotnet client-generator.dll --namespace "Arc56.Generated.nuts_and_bolts_dev.algonaut.full_857dd1d5" \
  --url https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/algonaut_abi_model/tests/fixtures/full.arc56.json
```

## Error

```
docker generator exited with code 1
--- stdout ---
File: artifacts/full_857dd1d5.arc56.json
Namespace: Arc56.Generated.nuts_and_bolts_dev.algonaut.full_857dd1d5

--- stderr ---
Error: could not generate a client from the spec: Unexpected character encountered while parsing value: [. Path 'structs.Outer[0].type', line 14, position 42.

```

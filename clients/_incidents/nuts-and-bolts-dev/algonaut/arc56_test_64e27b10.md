# Generator crash: arc56_test_64e27b10

- **Repo**: [nuts-and-bolts-dev/algonaut](https://github.com/nuts-and-bolts-dev/algonaut)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/tests/fixtures/arc56_test.arc56.json](https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/tests/fixtures/arc56_test.arc56.json)
- **Namespace used**: `Arc56.Generated.nuts_and_bolts_dev.algonaut.arc56_test_64e27b10`
- **Detected**: 2027-01-02T12:50:51.875573+00:00
- **Generator image**: `scholtz2/dotnet-avm-generated-client@sha256:23f962c15728699da4c86c52c95d65d4bca48d37e1e21665a2d9d2d181121ddf`

## Reproduce

```bash
docker run --rm -v "$(pwd):/app/out" scholtz2/dotnet-avm-generated-client:latest \
  dotnet client-generator.dll --namespace "Arc56.Generated.nuts_and_bolts_dev.algonaut.arc56_test_64e27b10" \
  --url https://raw.githubusercontent.com/nuts-and-bolts-dev/algonaut/HEAD/tests/fixtures/arc56_test.arc56.json
```

## Error

```
docker generator exited with code 1
--- stdout ---
File: artifacts/arc56_test_64e27b10.arc56.json
Namespace: Arc56.Generated.nuts_and_bolts_dev.algonaut.arc56_test_64e27b10

--- stderr ---
Error: could not generate a client from the spec: Unexpected character encountered while parsing value: [. Path 'structs.Inputs[0].type', line 80, position 25.

```

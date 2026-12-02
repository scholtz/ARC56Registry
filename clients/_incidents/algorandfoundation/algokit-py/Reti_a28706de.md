# Generator crash: Reti_a28706de

- **Repo**: [algorandfoundation/algokit-py](https://github.com/algorandfoundation/algokit-py)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/algorandfoundation/algokit-py/HEAD/algokit-client-generator-py/examples/smart_contracts/artifacts/reti/Reti.arc56.json](https://raw.githubusercontent.com/algorandfoundation/algokit-py/HEAD/algokit-client-generator-py/examples/smart_contracts/artifacts/reti/Reti.arc56.json)
- **Namespace used**: `Arc56.Generated.algorandfoundation.algokit_py.Reti_a28706de`
- **Detected**: 2026-12-02T00:47:25.968341+00:00
- **Generator image**: `scholtz2/dotnet-avm-generated-client@sha256:23f962c15728699da4c86c52c95d65d4bca48d37e1e21665a2d9d2d181121ddf`

## Reproduce

```bash
docker run --rm -v "$(pwd):/app/out" scholtz2/dotnet-avm-generated-client:latest \
  dotnet client-generator.dll --namespace "Arc56.Generated.algorandfoundation.algokit_py.Reti_a28706de" \
  --url https://raw.githubusercontent.com/algorandfoundation/algokit-py/HEAD/algokit-client-generator-py/examples/smart_contracts/artifacts/reti/Reti.arc56.json
```

## Error

```
docker generator exited with code 1
--- stdout ---
File: artifacts/Reti_a28706de.arc56.json
Namespace: Arc56.Generated.algorandfoundation.algokit_py.Reti_a28706de

--- stderr ---
Error: could not generate a client from the spec: Unexpected character encountered while parsing value: [. Path 'structs.ValidatorInfo[0].type', line 1087, position 17.

```

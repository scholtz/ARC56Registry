# Generated code fails to compile: State_a73c484b

- **Repo**: [algorandfoundation/algokit-py](https://github.com/algorandfoundation/algokit-py)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/algorandfoundation/algokit-py/HEAD/algokit-client-generator-py/examples/smart_contracts/artifacts/state/State.arc56.json](https://raw.githubusercontent.com/algorandfoundation/algokit-py/HEAD/algokit-client-generator-py/examples/smart_contracts/artifacts/state/State.arc56.json)
- **Namespace used**: `Arc56.Generated.algorandfoundation.algokit_py.State_a73c484b`
- **Detected**: 2026-12-02T00:47:53.039517+00:00
- **Generator image**: `scholtz2/dotnet-avm-generated-client@sha256:23f962c15728699da4c86c52c95d65d4bca48d37e1e21665a2d9d2d181121ddf`

## Reproduce

```bash
docker run --rm -v "$(pwd):/app/out" scholtz2/dotnet-avm-generated-client:latest \
  dotnet client-generator.dll --namespace "Arc56.Generated.algorandfoundation.algokit_py.State_a73c484b" \
  --url https://raw.githubusercontent.com/algorandfoundation/algokit-py/HEAD/algokit-client-generator-py/examples/smart_contracts/artifacts/state/State.arc56.json
```

## Error

```
/home/runner/work/ARC56Registry/ARC56Registry/clients/algorandfoundation/algokit-py/dotnet/src/State_a73c484b.cs(702,43): error CS0102: The type 'StateProxy' already contains a definition for 'Structs' [/home/runner/work/ARC56Registry/ARC56Registry/clients/algorandfoundation/algokit-py/dotnet/Arc56.Generated.algorandfoundation.algokit-py.csproj]
/home/runner/work/ARC56Registry/ARC56Registry/clients/algorandfoundation/algokit-py/dotnet/src/State_a73c484b.cs(702,43): error CS0102: The type 'StateProxy' already contains a definition for 'Structs' [/home/runner/work/ARC56Registry/ARC56Registry/clients/algorandfoundation/algokit-py/dotnet/Arc56.Generated.algorandfoundation.algokit-py.csproj]
```

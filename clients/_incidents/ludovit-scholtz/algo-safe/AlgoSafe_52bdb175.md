# Generated code fails to compile: AlgoSafe_52bdb175

- **Repo**: [ludovit-scholtz/algo-safe](https://github.com/ludovit-scholtz/algo-safe)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/ludovit-scholtz/algo-safe/HEAD/projects/algo-safe-contracts/clients/0ec5f00067169dae3414cffd9f2e04d8e2a91884d7fd0eb903c31aa409da6ead/AlgoSafe.arc56.json](https://raw.githubusercontent.com/ludovit-scholtz/algo-safe/HEAD/projects/algo-safe-contracts/clients/0ec5f00067169dae3414cffd9f2e04d8e2a91884d7fd0eb903c31aa409da6ead/AlgoSafe.arc56.json)
- **Namespace used**: `Arc56.Generated.ludovit_scholtz.algo_safe.AlgoSafe_52bdb175`
- **Detected**: 2026-12-24T12:59:49.841728+00:00
- **Generator image**: `scholtz2/dotnet-avm-generated-client@sha256:23f962c15728699da4c86c52c95d65d4bca48d37e1e21665a2d9d2d181121ddf`

## Reproduce

```bash
docker run --rm -v "$(pwd):/app/out" scholtz2/dotnet-avm-generated-client:latest \
  dotnet client-generator.dll --namespace "Arc56.Generated.ludovit_scholtz.algo_safe.AlgoSafe_52bdb175" \
  --url https://raw.githubusercontent.com/ludovit-scholtz/algo-safe/HEAD/projects/algo-safe-contracts/clients/0ec5f00067169dae3414cffd9f2e04d8e2a91884d7fd0eb903c31aa409da6ead/AlgoSafe.arc56.json
```

## Error

```
/home/runner/work/ARC56Registry/ARC56Registry/clients/ludovit-scholtz/algo-safe/dotnet/src/AlgoSafe_52bdb175.cs(2516,39): error CS8103: Combined length of user strings used by the program exceeds allowed limit. Try to decrease use of string literals or try the EXPERIMENTAL feature flag 'experimental-data-section-string-literals'. [/home/runner/work/ARC56Registry/ARC56Registry/clients/ludovit-scholtz/algo-safe/dotnet/Arc56.Generated.ludovit-scholtz.algo-safe.csproj]
/home/runner/work/ARC56Registry/ARC56Registry/clients/ludovit-scholtz/algo-safe/dotnet/src/AlgoSafe_52bdb175.cs(2516,39): error CS8103: Combined length of user strings used by the program exceeds allowed limit. Try to decrease use of string literals or try the EXPERIMENTAL feature flag 'experimental-data-section-string-literals'. [/home/runner/work/ARC56Registry/ARC56Registry/clients/ludovit-scholtz/algo-safe/dotnet/Arc56.Generated.ludovit-scholtz.algo-safe.csproj]
```

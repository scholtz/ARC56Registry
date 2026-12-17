# Generator crash: CipherTrustConsentRegistry_08b080d5 (Python)

- **Repo**: [Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System](https://github.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System)
- **Source ARC-56 spec**: [https://raw.githubusercontent.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/HEAD/contracts/arc56/CipherTrustConsentRegistry.arc56.json](https://raw.githubusercontent.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/HEAD/contracts/arc56/CipherTrustConsentRegistry.arc56.json)
- **Detected**: 2026-12-17T14:07:48.950167+00:00
- **Generator package**: `algokit-client-generator==2.2.0`

## Reproduce

```bash
pip install algokit-client-generator
curl -sL https://raw.githubusercontent.com/Premkumar1845/Zero-Knowledge-Proof-Privacy-Compilance-System/HEAD/contracts/arc56/CipherTrustConsentRegistry.arc56.json -o application.json
algokitgen-py -a application.json -o client.generated.py -m minimal
```

## Error

```
algokitgen-py exited with code 1
--- stdout ---

--- stderr ---
Traceback (most recent call last):
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_client_generator/spec.py", line 349, in load_from_json
    return Arc56Contract.from_json(raw_json)
           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_utils/applications/app_spec/arc56.py", line 928, in from_json
    return Arc56Contract.from_dict(json.loads(application_spec))
           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_utils/applications/app_spec/arc56.py", line 899, in from_dict
    data["methods"] = [Method.from_dict(item) for item in data["methods"]]
                       ^^^^^^^^^^^^^^^^^^^^^^
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_utils/applications/app_spec/arc56.py", line 458, in from_dict
    data["actions"] = Actions.from_dict(data["actions"])
                                        ~~~~^^^^^^^^^^^
KeyError: 'actions'

The above exception was the direct cause of the following exception:

Traceback (most recent call last):
  File "/opt/hostedtoolcache/Python/3.12.16/x64/bin/algokitgen-py", line 6, in <module>
    sys.exit(main())
             ^^^^^^
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_client_generator/cli.py", line 93, in main
    process(parser)
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_client_generator/cli.py", line 86, in process
    generate_client(app_spec, output, preserve_names=args.preserve_names, mode=args.mode)
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_client_generator/writer.py", line 20, in generate_client
    app_spec = load_from_json(input_path)
               ^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/opt/hostedtoolcache/Python/3.12.16/x64/lib/python3.12/site-packages/algokit_client_generator/spec.py", line 351, in load_from_json
    raise ValueError("Invalid application.json") from ex
ValueError: Invalid application.json

```

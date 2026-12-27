using System;
using Algorand;
using Algorand.Algod;
using Algorand.Algod.Model;
using Algorand.Algod.Model.Transactions;
using AVM.ClientGenerator;
using AVM.ClientGenerator.Core;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AVM.ClientGenerator.ABI.ARC56;
using Algorand.AVM.ClientGenerator.ABI.ARC56;

namespace Arc56.Generated.PrathamKalburgi.AlgoPay_Oracle.AlgoPayOracle_a0abb3f9
{


    //
    // 
    //    AlgoPay Oracle — trustless on-chain payment verification with oracle rotation.
    //
    //    Oracle registry:
    //        Box key   = oracle Ed25519 pubkey (32 bytes)
    //        Box value = b"1" (existence flag)
    //        Any registered oracle can sign valid proofs.
    //        Creator can add / remove oracles at any time.
    //
    //    Trust model:
    //        - No hardcoded pubkeys — oracles registered at deploy time and rotatable
    //        - Contract verifies Ed25519 sig against registered oracle registry
    //        - Replay protection via separate payment_id boxes
    //        - Time-bound proofs (5 min validity window)
    //        - Minimum amount enforced on-chain
    //    
    //
    public class AlgoPayOracleProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public AlgoPayOracleProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
        }

        public class Events
        {
            public class PaymentVerifiedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 120, 212, 30, 16 };
                public const string Signature = "PaymentVerified(string,string,uint64,string,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string PaymentId { get; set; }
                public string Action { get; set; }
                public ulong Amount { get; set; }
                public string Currency { get; set; }
                public ulong Timestamp { get; set; }

                public static PaymentVerifiedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new PaymentVerifiedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexPaymentId = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vPaymentId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vPaymentId.Decode(eventData.Skip(indexPaymentId).ToArray());
                    var valuePaymentId = vPaymentId.ToValue();
                    if (valuePaymentId is string vPaymentIdValue) { ret.PaymentId = vPaymentIdValue; }
                    var indexAction = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAction = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vAction.Decode(eventData.Skip(indexAction).ToArray());
                    var valueAction = vAction.ToValue();
                    if (valueAction is string vActionValue) { ret.Action = vActionValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAmount = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAmount.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAmount = vAmount.ToValue();
                    if (valueAmount is ulong vAmountValue) { ret.Amount = vAmountValue; }
                    var indexCurrency = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vCurrency = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vCurrency.Decode(eventData.Skip(indexCurrency).ToArray());
                    var valueCurrency = vCurrency.ToValue();
                    if (valueCurrency is string vCurrencyValue) { ret.Currency = vCurrencyValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vTimestamp = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vTimestamp.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueTimestamp = vTimestamp.ToValue();
                    if (valueTimestamp is ulong vTimestampValue) { ret.Timestamp = vTimestampValue; }
                    return ret;

                }

            }

        }

        ///<summary>
        ///Deploy contract state.
        ///initial_oracle_pubkey is kept for backend/API compatibility, but the first oracle is registered after deploy to avoid box MBR issues during app creation.
        ///</summary>
        /// <param name="initial_oracle_pubkey"> </param>
        public async Task Create(byte[] initial_oracle_pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 142, 121, 53, 141 };
            var initial_oracle_pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); initial_oracle_pubkeyAbi.From(initial_oracle_pubkey);

            var result = await base.CallApp(new List<object> { abiHandle, initial_oracle_pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Create_Transactions(byte[] initial_oracle_pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 142, 121, 53, 141 };
            var initial_oracle_pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); initial_oracle_pubkeyAbi.From(initial_oracle_pubkey);

            return await base.MakeTransactionList(new List<object> { abiHandle, initial_oracle_pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="new_amount"> </param>
        public async Task SetMinAmount(ulong new_amount, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 193, 36, 76, 213 };
            var new_amountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); new_amountAbi.From(new_amount);

            var result = await base.CallApp(new List<object> { abiHandle, new_amountAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetMinAmount_Transactions(ulong new_amount, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 193, 36, 76, 213 };
            var new_amountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); new_amountAbi.From(new_amount);

            return await base.MakeTransactionList(new List<object> { abiHandle, new_amountAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Register the first oracle after deployment.
        ///This keeps deployment stable while preserving the same oracle registry model and backend-facing verification flow.
        ///</summary>
        /// <param name="initial_oracle_pubkey"> </param>
        public async Task BootstrapOracle(byte[] initial_oracle_pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 60, 34, 56, 135 };
            var initial_oracle_pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); initial_oracle_pubkeyAbi.From(initial_oracle_pubkey);

            var result = await base.CallApp(new List<object> { abiHandle, initial_oracle_pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> BootstrapOracle_Transactions(byte[] initial_oracle_pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 60, 34, 56, 135 };
            var initial_oracle_pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); initial_oracle_pubkeyAbi.From(initial_oracle_pubkey);

            return await base.MakeTransactionList(new List<object> { abiHandle, initial_oracle_pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Register a new oracle. Only the contract creator can call this.
        ///pubkey: 32-byte Ed25519 pubkey of the oracle to add. Requires contract to be funded for box MBR (~15700 microALGO per oracle).
        ///</summary>
        /// <param name="pubkey"> </param>
        public async Task AddOracle(byte[] pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 108, 79, 94, 214 };
            var pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); pubkeyAbi.From(pubkey);

            var result = await base.CallApp(new List<object> { abiHandle, pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> AddOracle_Transactions(byte[] pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 108, 79, 94, 214 };
            var pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); pubkeyAbi.From(pubkey);

            return await base.MakeTransactionList(new List<object> { abiHandle, pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Deregister an oracle. Only creator. Reclaims box MBR.
        ///After removal, proofs signed by this oracle will be rejected.
        ///</summary>
        /// <param name="pubkey"> </param>
        public async Task RemoveOracle(byte[] pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 160, 199, 183, 213 };
            var pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); pubkeyAbi.From(pubkey);

            var result = await base.CallApp(new List<object> { abiHandle, pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> RemoveOracle_Transactions(byte[] pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 160, 199, 183, 213 };
            var pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); pubkeyAbi.From(pubkey);

            return await base.MakeTransactionList(new List<object> { abiHandle, pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Read-only: check if a pubkey is a registered oracle.
        ///</summary>
        /// <param name="pubkey"> </param>
        public async Task<bool> IsOracle(byte[] pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 252, 193, 101, 97 };
            var pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); pubkeyAbi.From(pubkey);

            var result = await base.SimApp(new List<object> { abiHandle, pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.Bool();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToBoolean(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> IsOracle_Transactions(byte[] pubkey, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 252, 193, 101, 97 };
            var pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); pubkeyAbi.From(pubkey);

            return await base.MakeTransactionList(new List<object> { abiHandle, pubkeyAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Verify an oracle-signed payment proof.
        ///Checks (in order):   1. Amount >= MIN_AMOUNT   2. Proof not expired (timestamp within 5 min)   3. oracle_pubkey is a registered oracle   4. Ed25519 signature is valid   5. payment_id not already processed (replay protection)
        ///On success: stores payment_id, increments counter, emits ARC-28 event.
        ///Box references required in the ATC call:   - oracle_pubkey bytes  (oracle registry lookup)   - payment_id bytes     (replay protection write)
        ///</summary>
        /// <param name="payment_id"> </param>
        /// <param name="action"> </param>
        /// <param name="amount"> </param>
        /// <param name="currency"> </param>
        /// <param name="timestamp"> </param>
        /// <param name="app_id"> </param>
        /// <param name="oracle_pubkey"> </param>
        /// <param name="signature"> </param>
        public async Task<bool> VerifyPayment(string payment_id, string action, ulong amount, string currency, ulong timestamp, ulong app_id, byte[] oracle_pubkey, byte[] signature, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 255, 230, 234, 89 };
            var payment_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); payment_idAbi.From(payment_id);
            var actionAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); actionAbi.From(action);
            var amountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); amountAbi.From(amount);
            var currencyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); currencyAbi.From(currency);
            var timestampAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); timestampAbi.From(timestamp);
            var app_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); app_idAbi.From(app_id);
            var oracle_pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); oracle_pubkeyAbi.From(oracle_pubkey);
            var signatureAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); signatureAbi.From(signature);

            var result = await base.CallApp(new List<object> { abiHandle, payment_idAbi, actionAbi, amountAbi, currencyAbi, timestampAbi, app_idAbi, oracle_pubkeyAbi, signatureAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.Bool();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToBoolean(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> VerifyPayment_Transactions(string payment_id, string action, ulong amount, string currency, ulong timestamp, ulong app_id, byte[] oracle_pubkey, byte[] signature, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 255, 230, 234, 89 };
            var payment_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); payment_idAbi.From(payment_id);
            var actionAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); actionAbi.From(action);
            var amountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); amountAbi.From(amount);
            var currencyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); currencyAbi.From(currency);
            var timestampAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); timestampAbi.From(timestamp);
            var app_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); app_idAbi.From(app_id);
            var oracle_pubkeyAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); oracle_pubkeyAbi.From(oracle_pubkey);
            var signatureAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); signatureAbi.From(signature);

            return await base.MakeTransactionList(new List<object> { abiHandle, payment_idAbi, actionAbi, amountAbi, currencyAbi, timestampAbi, app_idAbi, oracle_pubkeyAbi, signatureAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Budget padding. Called in atomic group before verify_payment
        ///to pool opcode budget for ed25519verify_bare (cost: 1900). 3x nop + 1x verify = 4 * 700 base + 1900 ed25519 = sufficient budget.
        ///</summary>
        public async Task Nop(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 88, 117, 159, 162 };

            var result = await base.CallApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Nop_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 88, 117, 159, 162 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Has this payment_id (canonical namespaced ID) already been verified?
        ///</summary>
        /// <param name="payment_id"> </param>
        public async Task<bool> CheckPayment(string payment_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 164, 181, 234, 109 };
            var payment_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); payment_idAbi.From(payment_id);

            var result = await base.SimApp(new List<object> { abiHandle, payment_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.Bool();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToBoolean(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> CheckPayment_Transactions(string payment_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 164, 181, 234, 109 };
            var payment_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); payment_idAbi.From(payment_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, payment_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Total verified payments across all oracles.
        ///</summary>
        public async Task<ulong> GetStats(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 242, 235, 41, 54 };

            var result = await base.SimApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToUInt64(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> GetStats_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 242, 235, 41, 54 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Number of registered oracles.
        ///</summary>
        public async Task<ulong> GetOracleCount(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 206, 78, 189, 89 };

            var result = await base.SimApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToUInt64(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> GetOracleCount_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 206, 78, 189, 89 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Creator-only: update or delete the contract.
        ///</summary>
        public async Task Admin(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 208, 67, 148, 115 };

            var result = await base.CallApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Admin_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 208, 67, 148, 115 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Constructor Bare Action
        ///</summary>
        public async Task CreateApplication(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.CreateApplication)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 0, 193, 250, 21 };

            var result = await base.CallApp(new List<object> { }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> CreateApplication_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.CreateApplication)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 0, 193, 250, 21 };

            return await base.MakeTransactionList(new List<object> { }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        protected override ulong? ExtraProgramPages { get; set; } = 0;
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiQWxnb1BheU9yYWNsZSIsImRlc2MiOiJcbiAgICBBbGdvUGF5IE9yYWNsZSDigJQgdHJ1c3RsZXNzIG9uLWNoYWluIHBheW1lbnQgdmVyaWZpY2F0aW9uIHdpdGggb3JhY2xlIHJvdGF0aW9uLlxuXG4gICAgT3JhY2xlIHJlZ2lzdHJ5OlxuICAgICAgICBCb3gga2V5ICAgPSBvcmFjbGUgRWQyNTUxOSBwdWJrZXkgKDMyIGJ5dGVzKVxuICAgICAgICBCb3ggdmFsdWUgPSBiXCIxXCIgKGV4aXN0ZW5jZSBmbGFnKVxuICAgICAgICBBbnkgcmVnaXN0ZXJlZCBvcmFjbGUgY2FuIHNpZ24gdmFsaWQgcHJvb2ZzLlxuICAgICAgICBDcmVhdG9yIGNhbiBhZGQgLyByZW1vdmUgb3JhY2xlcyBhdCBhbnkgdGltZS5cblxuICAgIFRydXN0IG1vZGVsOlxuICAgICAgICAtIE5vIGhhcmRjb2RlZCBwdWJrZXlzIOKAlCBvcmFjbGVzIHJlZ2lzdGVyZWQgYXQgZGVwbG95IHRpbWUgYW5kIHJvdGF0YWJsZVxuICAgICAgICAtIENvbnRyYWN0IHZlcmlmaWVzIEVkMjU1MTkgc2lnIGFnYWluc3QgcmVnaXN0ZXJlZCBvcmFjbGUgcmVnaXN0cnlcbiAgICAgICAgLSBSZXBsYXkgcHJvdGVjdGlvbiB2aWEgc2VwYXJhdGUgcGF5bWVudF9pZCBib3hlc1xuICAgICAgICAtIFRpbWUtYm91bmQgcHJvb2ZzICg1IG1pbiB2YWxpZGl0eSB3aW5kb3cpXG4gICAgICAgIC0gTWluaW11bSBhbW91bnQgZW5mb3JjZWQgb24tY2hhaW5cbiAgICAiLCJuZXR3b3JrcyI6e30sInN0cnVjdHMiOnt9LCJNZXRob2RzIjpbeyJuYW1lIjoiY3JlYXRlIiwiZGVzYyI6IkRlcGxveSBjb250cmFjdCBzdGF0ZS5cbmluaXRpYWxfb3JhY2xlX3B1YmtleSBpcyBrZXB0IGZvciBiYWNrZW5kL0FQSSBjb21wYXRpYmlsaXR5LCBidXQgdGhlIGZpcnN0IG9yYWNsZSBpcyByZWdpc3RlcmVkIGFmdGVyIGRlcGxveSB0byBhdm9pZCBib3ggTUJSIGlzc3VlcyBkdXJpbmcgYXBwIGNyZWF0aW9uLiIsImFyZ3MiOlt7InR5cGUiOiJieXRlW10iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpbml0aWFsX29yYWNsZV9wdWJrZXkiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbIk5vT3AiXSwiY2FsbCI6W119LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic2V0X21pbl9hbW91bnQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoibmV3X2Ftb3VudCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJib290c3RyYXBfb3JhY2xlIiwiZGVzYyI6IlJlZ2lzdGVyIHRoZSBmaXJzdCBvcmFjbGUgYWZ0ZXIgZGVwbG95bWVudC5cblRoaXMga2VlcHMgZGVwbG95bWVudCBzdGFibGUgd2hpbGUgcHJlc2VydmluZyB0aGUgc2FtZSBvcmFjbGUgcmVnaXN0cnkgbW9kZWwgYW5kIGJhY2tlbmQtZmFjaW5nIHZlcmlmaWNhdGlvbiBmbG93LiIsImFyZ3MiOlt7InR5cGUiOiJieXRlW10iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpbml0aWFsX29yYWNsZV9wdWJrZXkiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiYWRkX29yYWNsZSIsImRlc2MiOiJSZWdpc3RlciBhIG5ldyBvcmFjbGUuIE9ubHkgdGhlIGNvbnRyYWN0IGNyZWF0b3IgY2FuIGNhbGwgdGhpcy5cbnB1YmtleTogMzItYnl0ZSBFZDI1NTE5IHB1YmtleSBvZiB0aGUgb3JhY2xlIHRvIGFkZC4gUmVxdWlyZXMgY29udHJhY3QgdG8gYmUgZnVuZGVkIGZvciBib3ggTUJSICh+MTU3MDAgbWljcm9BTEdPIHBlciBvcmFjbGUpLiIsImFyZ3MiOlt7InR5cGUiOiJieXRlW10iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJwdWJrZXkiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoicmVtb3ZlX29yYWNsZSIsImRlc2MiOiJEZXJlZ2lzdGVyIGFuIG9yYWNsZS4gT25seSBjcmVhdG9yLiBSZWNsYWltcyBib3ggTUJSLlxuQWZ0ZXIgcmVtb3ZhbCwgcHJvb2ZzIHNpZ25lZCBieSB0aGlzIG9yYWNsZSB3aWxsIGJlIHJlamVjdGVkLiIsImFyZ3MiOlt7InR5cGUiOiJieXRlW10iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJwdWJrZXkiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiaXNfb3JhY2xlIiwiZGVzYyI6IlJlYWQtb25seTogY2hlY2sgaWYgYSBwdWJrZXkgaXMgYSByZWdpc3RlcmVkIG9yYWNsZS4iLCJhcmdzIjpbeyJ0eXBlIjoiYnl0ZVtdIiwic3RydWN0IjpudWxsLCJuYW1lIjoicHVia2V5IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6ImJvb2wiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOnRydWUsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoidmVyaWZ5X3BheW1lbnQiLCJkZXNjIjoiVmVyaWZ5IGFuIG9yYWNsZS1zaWduZWQgcGF5bWVudCBwcm9vZi5cbkNoZWNrcyAoaW4gb3JkZXIpOiAgIDEuIEFtb3VudCA+PSBNSU5fQU1PVU5UICAgMi4gUHJvb2Ygbm90IGV4cGlyZWQgKHRpbWVzdGFtcCB3aXRoaW4gNSBtaW4pICAgMy4gb3JhY2xlX3B1YmtleSBpcyBhIHJlZ2lzdGVyZWQgb3JhY2xlICAgNC4gRWQyNTUxOSBzaWduYXR1cmUgaXMgdmFsaWQgICA1LiBwYXltZW50X2lkIG5vdCBhbHJlYWR5IHByb2Nlc3NlZCAocmVwbGF5IHByb3RlY3Rpb24pXG5PbiBzdWNjZXNzOiBzdG9yZXMgcGF5bWVudF9pZCwgaW5jcmVtZW50cyBjb3VudGVyLCBlbWl0cyBBUkMtMjggZXZlbnQuXG5Cb3ggcmVmZXJlbmNlcyByZXF1aXJlZCBpbiB0aGUgQVRDIGNhbGw6ICAgLSBvcmFjbGVfcHVia2V5IGJ5dGVzICAob3JhY2xlIHJlZ2lzdHJ5IGxvb2t1cCkgICAtIHBheW1lbnRfaWQgYnl0ZXMgICAgIChyZXBsYXkgcHJvdGVjdGlvbiB3cml0ZSkiLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoicGF5bWVudF9pZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiYWN0aW9uIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJhbW91bnQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImN1cnJlbmN5IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJ0aW1lc3RhbXAiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImFwcF9pZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYnl0ZVtdIiwic3RydWN0IjpudWxsLCJuYW1lIjoib3JhY2xlX3B1YmtleSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYnl0ZVtdIiwic3RydWN0IjpudWxsLCJuYW1lIjoic2lnbmF0dXJlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6ImJvb2wiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOlt7Im5hbWUiOiJQYXltZW50VmVyaWZpZWQiLCJkZXNjIjoiQVJDLTI4IGV2ZW50IGVtaXR0ZWQgb24gZXZlcnkgc3VjY2Vzc2Z1bCBwYXltZW50IHZlcmlmaWNhdGlvbi4iLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoicGF5bWVudF9pZCIsImRlc2MiOm51bGx9LHsidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImFjdGlvbiIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImFtb3VudCIsImRlc2MiOm51bGx9LHsidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImN1cnJlbmN5IiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoidGltZXN0YW1wIiwiZGVzYyI6bnVsbH1dfV0sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoibm9wIiwiZGVzYyI6IkJ1ZGdldCBwYWRkaW5nLiBDYWxsZWQgaW4gYXRvbWljIGdyb3VwIGJlZm9yZSB2ZXJpZnlfcGF5bWVudFxudG8gcG9vbCBvcGNvZGUgYnVkZ2V0IGZvciBlZDI1NTE5dmVyaWZ5X2JhcmUgKGNvc3Q6IDE5MDApLiAzeCBub3AgKyAxeCB2ZXJpZnkgPSA0ICogNzAwIGJhc2UgKyAxOTAwIGVkMjU1MTkgPSBzdWZmaWNpZW50IGJ1ZGdldC4iLCJhcmdzIjpbXSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiY2hlY2tfcGF5bWVudCIsImRlc2MiOiJIYXMgdGhpcyBwYXltZW50X2lkIChjYW5vbmljYWwgbmFtZXNwYWNlZCBJRCkgYWxyZWFkeSBiZWVuIHZlcmlmaWVkPyIsImFyZ3MiOlt7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJwYXltZW50X2lkIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6ImJvb2wiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOnRydWUsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiZ2V0X3N0YXRzIiwiZGVzYyI6IlRvdGFsIHZlcmlmaWVkIHBheW1lbnRzIGFjcm9zcyBhbGwgb3JhY2xlcy4iLCJhcmdzIjpbXSwicmV0dXJucyI6eyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5Ijp0cnVlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6ImdldF9vcmFjbGVfY291bnQiLCJkZXNjIjoiTnVtYmVyIG9mIHJlZ2lzdGVyZWQgb3JhY2xlcy4iLCJhcmdzIjpbXSwicmV0dXJucyI6eyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5Ijp0cnVlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6ImFkbWluIiwiZGVzYyI6IkNyZWF0b3Itb25seTogdXBkYXRlIG9yIGRlbGV0ZSB0aGUgY29udHJhY3QuIiwiYXJncyI6W10sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiVXBkYXRlQXBwbGljYXRpb24iLCJEZWxldGVBcHBsaWNhdGlvbiJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19XSwic3RhdGUiOnsic2NoZW1hIjp7Imdsb2JhbCI6eyJpbnRzIjozLCJieXRlcyI6MH0sImxvY2FsIjp7ImludHMiOjAsImJ5dGVzIjowfX0sImtleXMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9fSwibWFwcyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH19fSwiYmFyZUFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6W119LCJzb3VyY2VJbmZvIjp7ImFwcHJvdmFsIjp7InNvdXJjZUluZm8iOlt7InBjIjpbMjYyXSwiZXJyb3JNZXNzYWdlIjoiYWxyZWFkeSBpbml0aWFsaXplZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzM1NF0sImVycm9yTWVzc2FnZSI6ImNhbm5vdCByZW1vdmUgbGFzdCBvcmFjbGUiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls1MTJdLCJlcnJvck1lc3NhZ2UiOiJjaGVjayBzZWxmLm1pbl9hbW91bnQgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjYwLDMyMCwzNTAsNzUxXSwiZXJyb3JNZXNzYWdlIjoiY2hlY2sgc2VsZi5vcmFjbGVfY291bnQgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNjI4LDc0MF0sImVycm9yTWVzc2FnZSI6ImNoZWNrIHNlbGYudG90YWxfdmVyaWZpZWQgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNTE0XSwiZXJyb3JNZXNzYWdlIjoiaW5zdWZmaWNpZW50IHBheW1lbnQgYW1vdW50IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTkwLDI0MywyODUsMzMzLDM3Myw0MDYsNDIyLDQ0OSw0ODUsNTAwLDcxMF0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgYXJyYXkgbGVuZ3RoIGhlYWRlciIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE5NywyNTAsMjkyLDM0MCwzODAsNDE1LDQzMSw0NTUsNDkxLDUwNiw3MTddLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC5keW5hbWljX2FycmF5PGFyYzQudWludDg+IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjI1LDQ0MCw0NjYsNDc2XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQudWludDY0IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNjE1XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBvcmFjbGUgc2lnbmF0dXJlIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjMxLDI1NiwyOTgsMzQ2XSwiZXJyb3JNZXNzYWdlIjoib25seSBjcmVhdG9yIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNzY0XSwiZXJyb3JNZXNzYWdlIjoib25seSBjcmVhdG9yIGNhbiB1cGRhdGUvZGVsZXRlIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMzEzXSwiZXJyb3JNZXNzYWdlIjoib3JhY2xlIGFscmVhZHkgcmVnaXN0ZXJlZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzM2MCw1MzldLCJlcnJvck1lc3NhZ2UiOiJvcmFjbGUgbm90IHJlZ2lzdGVyZWQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls2MjFdLCJlcnJvck1lc3NhZ2UiOiJwYXltZW50IGFscmVhZHkgcHJvY2Vzc2VkIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNzAxXSwiZXJyb3JNZXNzYWdlIjoicHJvb2YgZXhwaXJlZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzU0N10sImVycm9yTWVzc2FnZSI6InByb29mIG5vdCB2YWxpZCBmb3IgdGhpcyBhcHAiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyMDUsMjcxLDMwN10sImVycm9yTWVzc2FnZSI6InB1YmtleSBtdXN0IGJlIDMyIGJ5dGVzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNTI5XSwiZXJyb3JNZXNzYWdlIjoidGltZXN0YW1wIHRvbyBmYXIgaW4gZnV0dXJlIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfV0sInBjT2Zmc2V0TWV0aG9kIjoibm9uZSJ9LCJjbGVhciI6eyJzb3VyY2VJbmZvIjpbXSwicGNPZmZzZXRNZXRob2QiOiJub25lIn19LCJzb3VyY2UiOnsiYXBwcm92YWwiOiJJM0J5WVdkdFlTQjJaWEp6YVc5dUlERXhDaU53Y21GbmJXRWdkSGx3WlhSeVlXTnJJR1poYkhObENnb3ZMeUJoYkdkdmNIa3VZWEpqTkM1QlVrTTBRMjl1ZEhKaFkzUXVZWEJ3Y205MllXeGZjSEp2WjNKaGJTZ3BJQzArSUhWcGJuUTJORG9LYldGcGJqb0tJQ0FnSUdsdWRHTmliRzlqYXlBd0lERWdNaUE0Q2lBZ0lDQmllWFJsWTJKc2IyTnJJQ0p2Y21GamJHVmZZMjkxYm5RaUlDSjBiM1JoYkY5MlpYSnBabWxsWkNJZ01IZ3hOVEZtTjJNM05TQWliV2x1WDJGdGIzVnVkQ0lnTUhnek1Rb2dJQ0FnTHk4Z1FXeG5iMUJoZVU5eVlXTnNaUzV3ZVRveU9Bb2dJQ0FnTHk4Z1kyeGhjM01nUVd4bmIxQmhlVTl5WVdOc1pTaEJVa00wUTI5dWRISmhZM1FwT2dvZ0lDQWdjSFZ6YUdKNWRHVnpJREI0WkRBME16azBOek1nTHk4Z2JXVjBhRzlrSUNKaFpHMXBiaWdwZG05cFpDSUtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklEQUtJQ0FnSUcxaGRHTm9JRzFoYVc1ZllXUnRhVzVmY205MWRHVkFOQW9LYldGcGJsOXpkMmwwWTJoZlkyRnpaVjl1WlhoMFFEVTZDaUFnSUNBdkx5QkJiR2R2VUdGNVQzSmhZMnhsTG5CNU9qSTRDaUFnSUNBdkx5QmpiR0Z6Y3lCQmJHZHZVR0Y1VDNKaFkyeGxLRUZTUXpSRGIyNTBjbUZqZENrNkNpQWdJQ0IwZUc0Z1QyNURiMjF3YkdWMGFXOXVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUUtJQ0FnSUhSNGJpQkJjSEJzYVdOaGRHbHZia2xFQ2lBZ0lDQmllaUJ0WVdsdVgyTnlaV0YwWlY5T2IwOXdRREU0Q2lBZ0lDQndkWE5vWW5sMFpYTnpJREI0WXpFeU5EUmpaRFVnTUhnell6SXlNemc0TnlBd2VEWmpOR1kxWldRMklEQjRZVEJqTjJJM1pEVWdNSGhtWTJNeE5qVTJNU0F3ZUdabVpUWmxZVFU1SURCNE5UZzNOVGxtWVRJZ01IaGhOR0kxWldFMlpDQXdlR1l5WldJeU9UTTJJREI0WTJVMFpXSmtOVGtnTHk4Z2JXVjBhRzlrSUNKelpYUmZiV2x1WDJGdGIzVnVkQ2gxYVc1ME5qUXBkbTlwWkNJc0lHMWxkR2h2WkNBaVltOXZkSE4wY21Gd1gyOXlZV05zWlNoaWVYUmxXMTBwZG05cFpDSXNJRzFsZEdodlpDQWlZV1JrWDI5eVlXTnNaU2hpZVhSbFcxMHBkbTlwWkNJc0lHMWxkR2h2WkNBaWNtVnRiM1psWDI5eVlXTnNaU2hpZVhSbFcxMHBkbTlwWkNJc0lHMWxkR2h2WkNBaWFYTmZiM0poWTJ4bEtHSjVkR1ZiWFNsaWIyOXNJaXdnYldWMGFHOWtJQ0oyWlhKcFpubGZjR0Y1YldWdWRDaHpkSEpwYm1jc2MzUnlhVzVuTEhWcGJuUTJOQ3h6ZEhKcGJtY3NkV2x1ZERZMExIVnBiblEyTkN4aWVYUmxXMTBzWW5sMFpWdGRLV0p2YjJ3aUxDQnRaWFJvYjJRZ0ltNXZjQ2dwZG05cFpDSXNJRzFsZEdodlpDQWlZMmhsWTJ0ZmNHRjViV1Z1ZENoemRISnBibWNwWW05dmJDSXNJRzFsZEdodlpDQWlaMlYwWDNOMFlYUnpLQ2wxYVc1ME5qUWlMQ0J0WlhSb2IyUWdJbWRsZEY5dmNtRmpiR1ZmWTI5MWJuUW9LWFZwYm5RMk5DSUtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklEQUtJQ0FnSUcxaGRHTm9JSE5sZEY5dGFXNWZZVzF2ZFc1MElHSnZiM1J6ZEhKaGNGOXZjbUZqYkdVZ1lXUmtYMjl5WVdOc1pTQnlaVzF2ZG1WZmIzSmhZMnhsSUdselgyOXlZV05zWlNCMlpYSnBabmxmY0dGNWJXVnVkQ0J0WVdsdVgyNXZjRjl5YjNWMFpVQXhNeUJqYUdWamExOXdZWGx0Wlc1MElHZGxkRjl6ZEdGMGN5Qm5aWFJmYjNKaFkyeGxYMk52ZFc1MENpQWdJQ0JsY25JS0NtMWhhVzVmYm05d1gzSnZkWFJsUURFek9nb2dJQ0FnTHk4Z1FXeG5iMUJoZVU5eVlXTnNaUzV3ZVRveU1UWXRNakUzQ2lBZ0lDQXZMeUFqSU9LVWdPS1VnQ0J1YjNBZzRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0FDaUFnSUNBdkx5QkFZV0pwYldWMGFHOWtDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb2dJQ0FnY21WMGRYSnVDZ3B0WVdsdVgyTnlaV0YwWlY5T2IwOXdRREU0T2dvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG95T0FvZ0lDQWdMeThnWTJ4aGMzTWdRV3huYjFCaGVVOXlZV05zWlNoQlVrTTBRMjl1ZEhKaFkzUXBPZ29nSUNBZ2NIVnphR0o1ZEdWeklEQjRPR1UzT1RNMU9HUWdMeThnYldWMGFHOWtJQ0pqY21WaGRHVW9ZbmwwWlZ0ZEtYWnZhV1FpQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF3Q2lBZ0lDQnRZWFJqYUNCamNtVmhkR1VLSUNBZ0lHVnljZ29LYldGcGJsOWhaRzFwYmw5eWIzVjBaVUEwT2dvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG95TkRNdE1qUTBDaUFnSUNBdkx5QWpJT0tVZ09LVWdDQkJaRzFwYmlEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElBS0lDQWdJQzh2SUVCaFltbHRaWFJvYjJRb1lXeHNiM2RmWVdOMGFXOXVjejFiSWxWd1pHRjBaVUZ3Y0d4cFkyRjBhVzl1SWl3Z0lrUmxiR1YwWlVGd2NHeHBZMkYwYVc5dUlsMHBDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb2dJQ0FnZEhodUlFOXVRMjl0Y0d4bGRHbHZiZ29nSUNBZ2MyaHNDaUFnSUNCd2RYTm9hVzUwSURRNENpQWdJQ0FtQ2lBZ0lDQjBlRzRnUVhCd2JHbGpZWFJwYjI1SlJBb2dJQ0FnSmlZS0lDQWdJR0Z6YzJWeWRBb2dJQ0FnWWlCaFpHMXBiZ29LQ2k4dklFRnNaMjlRWVhsUGNtRmpiR1V1UVd4bmIxQmhlVTl5WVdOc1pTNWpjbVZoZEdWYmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncGpjbVZoZEdVNkNpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pVeExUVXlDaUFnSUNBdkx5QWpJT0tVZ09LVWdDQkRjbVZoZEdVZzRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0FDaUFnSUNBdkx5QkFZV0pwYldWMGFHOWtLR055WldGMFpUMGljbVZ4ZFdseVpTSXBDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JsZUhSeVlXTjBYM1ZwYm5ReE5pQXZMeUJ2YmlCbGNuSnZjam9nYVc1MllXeHBaQ0JoY25KaGVTQnNaVzVuZEdnZ2FHVmhaR1Z5Q2lBZ0lDQnBiblJqWHpJZ0x5OGdNZ29nSUNBZ0t3b2dJQ0FnWkdsbklERUtJQ0FnSUd4bGJnb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNWtlVzVoYldsalgyRnljbUY1UEdGeVl6UXVkV2x1ZERnK0NpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pZeENpQWdJQ0F2THlCaGMzTmxjblFnYVc1cGRHbGhiRjl2Y21GamJHVmZjSFZpYTJWNUxtNWhkR2wyWlM1c1pXNW5kR2dnUFQwZ1ZVbHVkRFkwS0RNeUtTd2dJbkIxWW10bGVTQnRkWE4wSUdKbElETXlJR0o1ZEdWeklnb2dJQ0FnWlhoMGNtRmpkQ0F5SURBS0lDQWdJR3hsYmdvZ0lDQWdjSFZ6YUdsdWRDQXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCd2RXSnJaWGtnYlhWemRDQmlaU0F6TWlCaWVYUmxjd29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUbzJNd29nSUNBZ0x5OGdjMlZzWmk1MGIzUmhiRjkyWlhKcFptbGxaQzUyWVd4MVpTQTlJRlZKYm5RMk5DZ3dLUW9nSUNBZ1lubDBaV05mTVNBdkx5QWlkRzkwWVd4ZmRtVnlhV1pwWldRaUNpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TmpRS0lDQWdJQzh2SUhObGJHWXViM0poWTJ4bFgyTnZkVzUwTG5aaGJIVmxJQ0FnUFNCVlNXNTBOalFvTUNrS0lDQWdJR0o1ZEdWalh6QWdMeThnSW05eVlXTnNaVjlqYjNWdWRDSUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z1FXeG5iMUJoZVU5eVlXTnNaUzV3ZVRvMk5Rb2dJQ0FnTHk4Z2MyVnNaaTV0YVc1ZllXMXZkVzUwTG5aaGJIVmxJRDBnVlVsdWREWTBLREV3TUNrS0lDQWdJR0o1ZEdWalh6TWdMeThnSW0xcGJsOWhiVzkxYm5RaUNpQWdJQ0J3ZFhOb2FXNTBJREV3TUFvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TlRFdE5USUtJQ0FnSUM4dklDTWc0cFNBNHBTQUlFTnlaV0YwWlNEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJQUtJQ0FnSUM4dklFQmhZbWx0WlhSb2IyUW9ZM0psWVhSbFBTSnlaWEYxYVhKbElpa0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDZ292THlCQmJHZHZVR0Y1VDNKaFkyeGxMa0ZzWjI5UVlYbFBjbUZqYkdVdWMyVjBYMjFwYmw5aGJXOTFiblJiY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwelpYUmZiV2x1WDJGdGIzVnVkRG9LSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZOamNLSUNBZ0lDOHZJRUJoWW1sdFpYUm9iMlFLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREVLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCcGJuUmpYek1nTHk4Z09Bb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNTFhVzUwTmpRS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TmprS0lDQWdJQzh2SUdGemMyVnlkQ0J2Y0M1VWVHNHVjMlZ1WkdWeUlEMDlJRzl3TGtkc2IySmhiQzVqY21WaGRHOXlYMkZrWkhKbGMzTXNJQ0p2Ym14NUlHTnlaV0YwYjNJaUNpQWdJQ0IwZUc0Z1UyVnVaR1Z5Q2lBZ0lDQm5iRzlpWVd3Z1EzSmxZWFJ2Y2tGa1pISmxjM01LSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2IyNXNlU0JqY21WaGRHOXlDaUFnSUNBdkx5QkJiR2R2VUdGNVQzSmhZMnhsTG5CNU9qY3dDaUFnSUNBdkx5QnpaV3htTG0xcGJsOWhiVzkxYm5RdWRtRnNkV1VnUFNCdVpYZGZZVzF2ZFc1MExtNWhkR2wyWlNBaklEd3RMUzBnUVV4TVQxY2dRVVJOU1U0Z1ZWQkVRVlJGVXdvZ0lDQWdZblJ2YVFvZ0lDQWdZbmwwWldOZk15QXZMeUFpYldsdVgyRnRiM1Z1ZENJS0lDQWdJSE4zWVhBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pZM0NpQWdJQ0F2THlCQVlXSnBiV1YwYUc5a0NpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdjbVYwZFhKdUNnb0tMeThnUVd4bmIxQmhlVTl5WVdOc1pTNUJiR2R2VUdGNVQzSmhZMnhsTG1KdmIzUnpkSEpoY0Y5dmNtRmpiR1ZiY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwaWIyOTBjM1J5WVhCZmIzSmhZMnhsT2dvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG8zTkFvZ0lDQWdMeThnUUdGaWFXMWxkR2h2WkFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1pYaDBjbUZqZEY5MWFXNTBNVFlnTHk4Z2IyNGdaWEp5YjNJNklHbHVkbUZzYVdRZ1lYSnlZWGtnYkdWdVozUm9JR2hsWVdSbGNnb2dJQ0FnYVc1MFkxOHlJQzh2SURJS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQnNaVzRLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUbzRNUW9nSUNBZ0x5OGdZWE56WlhKMElHOXdMbFI0Ymk1elpXNWtaWElnUFQwZ2IzQXVSMnh2WW1Gc0xtTnlaV0YwYjNKZllXUmtjbVZ6Y3l3Z0ltOXViSGtnWTNKbFlYUnZjaUlLSUNBZ0lIUjRiaUJUWlc1a1pYSUtJQ0FnSUdkc2IySmhiQ0JEY21WaGRHOXlRV1JrY21WemN3b2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJ2Ym14NUlHTnlaV0YwYjNJS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2T0RJS0lDQWdJQzh2SUdGemMyVnlkQ0J6Wld4bUxtOXlZV05zWlY5amIzVnVkQzUyWVd4MVpTQTlQU0JWU1c1ME5qUW9NQ2tzSUNKaGJISmxZV1I1SUdsdWFYUnBZV3hwZW1Wa0lnb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJR0o1ZEdWalh6QWdMeThnSW05eVlXTnNaVjlqYjNWdWRDSUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ2MyVnNaaTV2Y21GamJHVmZZMjkxYm5RZ1pYaHBjM1J6Q2lBZ0lDQWhDaUFnSUNCaGMzTmxjblFnTHk4Z1lXeHlaV0ZrZVNCcGJtbDBhV0ZzYVhwbFpBb2dJQ0FnTHk4Z1FXeG5iMUJoZVU5eVlXTnNaUzV3ZVRvNE13b2dJQ0FnTHk4Z1lYTnpaWEowSUdsdWFYUnBZV3hmYjNKaFkyeGxYM0IxWW10bGVTNXVZWFJwZG1VdWJHVnVaM1JvSUQwOUlGVkpiblEyTkNnek1pa3NJQ0p3ZFdKclpYa2diWFZ6ZENCaVpTQXpNaUJpZVhSbGN5SUtJQ0FnSUdWNGRISmhZM1FnTWlBd0NpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdjSFZ6YUdsdWRDQXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCd2RXSnJaWGtnYlhWemRDQmlaU0F6TWlCaWVYUmxjd29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUbzROUW9nSUNBZ0x5OGdiM0F1UW05NExuQjFkQ2hwYm1sMGFXRnNYMjl5WVdOc1pWOXdkV0pyWlhrdWJtRjBhWFpsTENCQ2VYUmxjeWhpSWpFaUtTa0tJQ0FnSUdKNWRHVmpJRFFnTHk4Z01IZ3pNUW9nSUNBZ1ltOTRYM0IxZEFvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG80TmdvZ0lDQWdMeThnYzJWc1ppNXZjbUZqYkdWZlkyOTFiblF1ZG1Gc2RXVWdQU0JWU1c1ME5qUW9NU2tLSUNBZ0lHSjVkR1ZqWHpBZ0x5OGdJbTl5WVdOc1pWOWpiM1Z1ZENJS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG8zTkFvZ0lDQWdMeThnUUdGaWFXMWxkR2h2WkFvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS0NpOHZJRUZzWjI5UVlYbFBjbUZqYkdVdVFXeG5iMUJoZVU5eVlXTnNaUzVoWkdSZmIzSmhZMnhsVzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS1lXUmtYMjl5WVdOc1pUb0tJQ0FnSUM4dklFRnNaMjlRWVhsUGNtRmpiR1V1Y0hrNk9EZ3RPRGtLSUNBZ0lDOHZJQ01nNHBTQTRwU0FJRTl5WVdOc1pTQnRZVzVoWjJWdFpXNTBJQ2hqY21WaGRHOXlJRzl1YkhrcElPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ0FvZ0lDQWdMeThnUUdGaWFXMWxkR2h2WkFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1pYaDBjbUZqZEY5MWFXNTBNVFlnTHk4Z2IyNGdaWEp5YjNJNklHbHVkbUZzYVdRZ1lYSnlZWGtnYkdWdVozUm9JR2hsWVdSbGNnb2dJQ0FnYVc1MFkxOHlJQzh2SURJS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQnNaVzRLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUbzVOZ29nSUNBZ0x5OGdZWE56WlhKMElHOXdMbFI0Ymk1elpXNWtaWElnUFQwZ2IzQXVSMnh2WW1Gc0xtTnlaV0YwYjNKZllXUmtjbVZ6Y3l3Z0ltOXViSGtnWTNKbFlYUnZjaUlLSUNBZ0lIUjRiaUJUWlc1a1pYSUtJQ0FnSUdkc2IySmhiQ0JEY21WaGRHOXlRV1JrY21WemN3b2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJ2Ym14NUlHTnlaV0YwYjNJS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2T1RjS0lDQWdJQzh2SUdGemMyVnlkQ0J3ZFdKclpYa3VibUYwYVhabExteGxibWQwYUNBOVBTQlZTVzUwTmpRb016SXBMQ0FpY0hWaWEyVjVJRzExYzNRZ1ltVWdNeklnWW5sMFpYTWlDaUFnSUNCbGVIUnlZV04wSURJZ01Bb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJSEIxYzJocGJuUWdNeklLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2NIVmlhMlY1SUcxMWMzUWdZbVVnTXpJZ1lubDBaWE1LSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZPVGtLSUNBZ0lDOHZJR0p2ZUY5MllXd3NJR0ZzY21WaFpIbGZaWGhwYzNSeklEMGdiM0F1UW05NExtZGxkQ2h3ZFdKclpYa3VibUYwYVhabEtRb2dJQ0FnWkhWd0NpQWdJQ0JpYjNoZmJHVnVDaUFnSUNCaWRYSjVJREVLSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZNVEF3Q2lBZ0lDQXZMeUJoYzNObGNuUWdibTkwSUdGc2NtVmhaSGxmWlhocGMzUnpMQ0FpYjNKaFkyeGxJR0ZzY21WaFpIa2djbVZuYVhOMFpYSmxaQ0lLSUNBZ0lDRUtJQ0FnSUdGemMyVnlkQ0F2THlCdmNtRmpiR1VnWVd4eVpXRmtlU0J5WldkcGMzUmxjbVZrQ2lBZ0lDQXZMeUJCYkdkdlVHRjVUM0poWTJ4bExuQjVPakV3TWdvZ0lDQWdMeThnYjNBdVFtOTRMbkIxZENod2RXSnJaWGt1Ym1GMGFYWmxMQ0JDZVhSbGN5aGlJakVpS1NrS0lDQWdJR0o1ZEdWaklEUWdMeThnTUhnek1Rb2dJQ0FnWW05NFgzQjFkQW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hNRE1LSUNBZ0lDOHZJSE5sYkdZdWIzSmhZMnhsWDJOdmRXNTBMblpoYkhWbElDczlJRlZKYm5RMk5DZ3hLUW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdKNWRHVmpYekFnTHk4Z0ltOXlZV05zWlY5amIzVnVkQ0lLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2djMlZzWmk1dmNtRmpiR1ZmWTI5MWJuUWdaWGhwYzNSekNpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdLd29nSUNBZ1lubDBaV05mTUNBdkx5QWliM0poWTJ4bFgyTnZkVzUwSWdvZ0lDQWdjM2RoY0FvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2T0RndE9Ea0tJQ0FnSUM4dklDTWc0cFNBNHBTQUlFOXlZV05zWlNCdFlXNWhaMlZ0Wlc1MElDaGpjbVZoZEc5eUlHOXViSGtwSU9LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnQW9nSUNBZ0x5OGdRR0ZpYVcxbGRHaHZaQW9nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUhKbGRIVnliZ29LQ2k4dklFRnNaMjlRWVhsUGNtRmpiR1V1UVd4bmIxQmhlVTl5WVdOc1pTNXlaVzF2ZG1WZmIzSmhZMnhsVzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS2NtVnRiM1psWDI5eVlXTnNaVG9LSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZNVEExQ2lBZ0lDQXZMeUJBWVdKcGJXVjBhRzlrQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF4Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JREVLSUNBZ0lHeGxiZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVrZVc1aGJXbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZytDaUFnSUNBdkx5QkJiR2R2VUdGNVQzSmhZMnhsTG5CNU9qRXhNUW9nSUNBZ0x5OGdZWE56WlhKMElHOXdMbFI0Ymk1elpXNWtaWElnUFQwZ2IzQXVSMnh2WW1Gc0xtTnlaV0YwYjNKZllXUmtjbVZ6Y3l3Z0ltOXViSGtnWTNKbFlYUnZjaUlLSUNBZ0lIUjRiaUJUWlc1a1pYSUtJQ0FnSUdkc2IySmhiQ0JEY21WaGRHOXlRV1JrY21WemN3b2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJ2Ym14NUlHTnlaV0YwYjNJS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TVRFeUNpQWdJQ0F2THlCaGMzTmxjblFnYzJWc1ppNXZjbUZqYkdWZlkyOTFiblF1ZG1Gc2RXVWdQaUJWU1c1ME5qUW9NU2tzSUNKallXNXViM1FnY21WdGIzWmxJR3hoYzNRZ2IzSmhZMnhsSWdvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHSjVkR1ZqWHpBZ0x5OGdJbTl5WVdOc1pWOWpiM1Z1ZENJS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMFgyVjRDaUFnSUNCaGMzTmxjblFnTHk4Z1kyaGxZMnNnYzJWc1ppNXZjbUZqYkdWZlkyOTFiblFnWlhocGMzUnpDaUFnSUNCa2RYQUtJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0ErQ2lBZ0lDQmhjM05sY25RZ0x5OGdZMkZ1Ym05MElISmxiVzkyWlNCc1lYTjBJRzl5WVdOc1pRb2dJQ0FnTHk4Z1FXeG5iMUJoZVU5eVlXTnNaUzV3ZVRveE1UUUtJQ0FnSUM4dklHVjRhWE4wWldRZ1BTQnZjQzVDYjNndVpHVnNaWFJsS0hCMVltdGxlUzV1WVhScGRtVXBDaUFnSUNCemQyRndDaUFnSUNCbGVIUnlZV04wSURJZ01Bb2dJQ0FnWW05NFgyUmxiQW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hNVFVLSUNBZ0lDOHZJR0Z6YzJWeWRDQmxlR2x6ZEdWa0xDQWliM0poWTJ4bElHNXZkQ0J5WldkcGMzUmxjbVZrSWdvZ0lDQWdZWE56WlhKMElDOHZJRzl5WVdOc1pTQnViM1FnY21WbmFYTjBaWEpsWkFvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG94TVRjS0lDQWdJQzh2SUhObGJHWXViM0poWTJ4bFgyTnZkVzUwTG5aaGJIVmxJQzA5SUZWSmJuUTJOQ2d4S1FvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lDMEtJQ0FnSUdKNWRHVmpYekFnTHk4Z0ltOXlZV05zWlY5amIzVnVkQ0lLSUNBZ0lITjNZWEFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUJCYkdkdlVHRjVUM0poWTJ4bExuQjVPakV3TlFvZ0lDQWdMeThnUUdGaWFXMWxkR2h2WkFvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS0NpOHZJRUZzWjI5UVlYbFBjbUZqYkdVdVFXeG5iMUJoZVU5eVlXTnNaUzVwYzE5dmNtRmpiR1ZiY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwcGMxOXZjbUZqYkdVNkNpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pFeE9Rb2dJQ0FnTHk4Z1FHRmlhVzFsZEdodlpDaHlaV0ZrYjI1c2VUMVVjblZsS1FvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1pYaDBjbUZqZEY5MWFXNTBNVFlnTHk4Z2IyNGdaWEp5YjNJNklHbHVkbUZzYVdRZ1lYSnlZWGtnYkdWdVozUm9JR2hsWVdSbGNnb2dJQ0FnYVc1MFkxOHlJQzh2SURJS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQnNaVzRLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hNaklLSUNBZ0lDOHZJR0p2ZUY5MllXd3NJR1Y0YVhOMGN5QTlJRzl3TGtKdmVDNW5aWFFvY0hWaWEyVjVMbTVoZEdsMlpTa0tJQ0FnSUdWNGRISmhZM1FnTWlBd0NpQWdJQ0JpYjNoZmJHVnVDaUFnSUNCaWRYSjVJREVLSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZNVEl6Q2lBZ0lDQXZMeUJ5WlhSMWNtNGdZWEpqTkM1Q2IyOXNLR1Y0YVhOMGN5a0tJQ0FnSUhCMWMyaGllWFJsY3lBd2VEQXdDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQnpaWFJpYVhRS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TVRFNUNpQWdJQ0F2THlCQVlXSnBiV1YwYUc5a0tISmxZV1J2Ym14NVBWUnlkV1VwQ2lBZ0lDQmllWFJsWTE4eUlDOHZJREI0TVRVeFpqZGpOelVLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdiRzluQ2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdRV3huYjFCaGVVOXlZV05zWlM1QmJHZHZVR0Y1VDNKaFkyeGxMblpsY21sbWVWOXdZWGx0Wlc1MFczSnZkWFJwYm1kZEtDa2dMVDRnZG05cFpEb0tkbVZ5YVdaNVgzQmhlVzFsYm5RNkNpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pFeU5TMHhNallLSUNBZ0lDOHZJQ01nNHBTQTRwU0FJSFpsY21sbWVWOXdZWGx0Wlc1MElPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdPS1VnT0tVZ09LVWdBb2dJQ0FnTHk4Z1FHRmlhVzFsZEdodlpBb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd2JpQXlDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnWlhoMGNtRmpkRjkxYVc1ME1UWWdMeThnYjI0Z1pYSnliM0k2SUdsdWRtRnNhV1FnWVhKeVlYa2diR1Z1WjNSb0lHaGxZV1JsY2dvZ0lDQWdhVzUwWTE4eUlDOHZJRElLSUNBZ0lDc0tJQ0FnSUhOM1lYQUtJQ0FnSUd4bGJnb2dJQ0FnWkhWd0NpQWdJQ0IxYm1OdmRtVnlJRElLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNZ29nSUNBZ1pIVndiaUF5Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1pYaDBjbUZqZEY5MWFXNTBNVFlnTHk4Z2IyNGdaWEp5YjNJNklHbHVkbUZzYVdRZ1lYSnlZWGtnYkdWdVozUm9JR2hsWVdSbGNnb2dJQ0FnYVc1MFkxOHlJQzh2SURJS0lDQWdJQ3NLSUNBZ0lITjNZWEFLSUNBZ0lHeGxiZ29nSUNBZ1pIVndDaUFnSUNCMWJtTnZkbVZ5SURJS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdVpIbHVZVzFwWTE5aGNuSmhlVHhoY21NMExuVnBiblE0UGdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTXdvZ0lDQWdaSFZ3YmlBeUNpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk15QXZMeUE0Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5WcGJuUTJOQW9nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdOQW9nSUNBZ1pIVndDaUFnSUNCamIzWmxjaUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTWdvZ0lDQWdLd29nSUNBZ2MzZGhjQW9nSUNBZ2JHVnVDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMbVI1Ym1GdGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9ENEtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklEVUtJQ0FnSUdSMWNBb2dJQ0FnWTI5MlpYSWdNZ29nSUNBZ1pIVndDaUFnSUNCc1pXNEtJQ0FnSUdsdWRHTmZNeUF2THlBNENpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1ZG1Gc2FXUWdiblZ0WW1WeUlHOW1JR0o1ZEdWeklHWnZjaUJoY21NMExuVnBiblEyTkFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTmdvZ0lDQWdaSFZ3Q2lBZ0lDQmpiM1psY2lBekNpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk15QXZMeUE0Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5WcGJuUTJOQW9nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdOd29nSUNBZ1pIVndDaUFnSUNCamIzWmxjaUF6Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTWdvZ0lDQWdLd29nSUNBZ2MzZGhjQW9nSUNBZ2JHVnVDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMbVI1Ym1GdGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9ENEtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklEZ0tJQ0FnSUdSMWNBb2dJQ0FnWTI5MlpYSWdNd29nSUNBZ1pIVndDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnWlhoMGNtRmpkRjkxYVc1ME1UWWdMeThnYjI0Z1pYSnliM0k2SUdsdWRtRnNhV1FnWVhKeVlYa2diR1Z1WjNSb0lHaGxZV1JsY2dvZ0lDQWdhVzUwWTE4eUlDOHZJRElLSUNBZ0lDc0tJQ0FnSUhOM1lYQUtJQ0FnSUd4bGJnb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNWtlVzVoYldsalgyRnljbUY1UEdGeVl6UXVkV2x1ZERnK0NpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pFMU5TMHhOVFlLSUNBZ0lDOHZJQ01nTVM0Z1RXbHVhVzExYlNCaGJXOTFiblFLSUNBZ0lDOHZJR0Z6YzJWeWRDQmhiVzkxYm5RdWJtRjBhWFpsSUQ0OUlITmxiR1l1YldsdVgyRnRiM1Z1ZEM1MllXeDFaU3dnSW1sdWMzVm1abWxqYVdWdWRDQndZWGx0Wlc1MElHRnRiM1Z1ZENJS0lDQWdJSE4zWVhBS0lDQWdJR0owYjJrS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQmllWFJsWTE4eklDOHZJQ0p0YVc1ZllXMXZkVzUwSWdvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUdGemMyVnlkQ0F2THlCamFHVmpheUJ6Wld4bUxtMXBibDloYlc5MWJuUWdaWGhwYzNSekNpQWdJQ0ErUFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1YzNWbVptbGphV1Z1ZENCd1lYbHRaVzUwSUdGdGIzVnVkQW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hOVGd0TVRZd0NpQWdJQ0F2THlBaklESXVJRlJwYldWemRHRnRjQ0IyWVd4cFpHbDBlU0RpZ0pRZ2FXWXZaV3h6WlNCd2NtVjJaVzUwY3lCVlNXNTBOalFnZFc1a1pYSm1iRzkzSUc5dUlHWjFkSFZ5WlNCMGFXMWxjM1JoYlhCekxnb2dJQ0FnTHk4Z0l5QlRkV0owY21GamRHbHZiaUJwY3lCellXWmxJR2x1SUdWaFkyZ2dZbkpoYm1Ob0lHSmxZMkYxYzJVZ2RHaGxJR1JwY21WamRHbHZiaUJwY3lCcmJtOTNiaTRLSUNBZ0lDOHZJR2xtSUhScGJXVnpkR0Z0Y0M1dVlYUnBkbVVnUGlCdmNDNUhiRzlpWVd3dWJHRjBaWE4wWDNScGJXVnpkR0Z0Y0RvS0lDQWdJR0owYjJrS0lDQWdJR1IxY0FvZ0lDQWdaMnh2WW1Gc0lFeGhkR1Z6ZEZScGJXVnpkR0Z0Y0FvZ0lDQWdQZ29nSUNBZ1lub2dkbVZ5YVdaNVgzQmhlVzFsYm5SZlpXeHpaVjlpYjJSNVFETUtJQ0FnSUM4dklFRnNaMjlRWVhsUGNtRmpiR1V1Y0hrNk1UWXhMVEUyTWdvZ0lDQWdMeThnSXlCUWNtOXZaaUJtY205dElIUm9aU0JtZFhSMWNtVTZJR0ZzYkc5M0lIVndJSFJ2SURNd0lITWdiMllnWTJ4dlkyc2djMnRsZHdvZ0lDQWdMeThnWVhOelpYSjBJSFJwYldWemRHRnRjQzV1WVhScGRtVWdMU0J2Y0M1SGJHOWlZV3d1YkdGMFpYTjBYM1JwYldWemRHRnRjQ0E4UFNCVlNXNTBOalFvTXpBcExDQWlkR2x0WlhOMFlXMXdJSFJ2YnlCbVlYSWdhVzRnWm5WMGRYSmxJZ29nSUNBZ1oyeHZZbUZzSUV4aGRHVnpkRlJwYldWemRHRnRjQW9nSUNBZ0xRb2dJQ0FnY0hWemFHbHVkQ0F6TUFvZ0lDQWdQRDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QjBhVzFsYzNSaGJYQWdkRzl2SUdaaGNpQnBiaUJtZFhSMWNtVUtDblpsY21sbWVWOXdZWGx0Wlc1MFgyRm1kR1Z5WDJsbVgyVnNjMlZBTkRvS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TVRZM0xURTJPQW9nSUNBZ0x5OGdJeUF6TGlCUGNtRmpiR1VnY21WbmFYTjBjbmtnWTJobFkyc0tJQ0FnSUM4dklHOXlZV05zWlY5aWIzaGZkbUZzTENCdmNtRmpiR1ZmY21WbmFYTjBaWEpsWkNBOUlHOXdMa0p2ZUM1blpYUW9iM0poWTJ4bFgzQjFZbXRsZVM1dVlYUnBkbVVwQ2lBZ0lDQmthV2NnTVFvZ0lDQWdaWGgwY21GamRDQXlJREFLSUNBZ0lHUjFjQW9nSUNBZ1ltOTRYMnhsYmdvZ0lDQWdZblZ5ZVNBeENpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pFMk9Rb2dJQ0FnTHk4Z1lYTnpaWEowSUc5eVlXTnNaVjl5WldkcGMzUmxjbVZrTENBaWIzSmhZMnhsSUc1dmRDQnlaV2RwYzNSbGNtVmtJZ29nSUNBZ1lYTnpaWEowSUM4dklHOXlZV05zWlNCdWIzUWdjbVZuYVhOMFpYSmxaQW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hOekVLSUNBZ0lDOHZJR0Z6YzJWeWRDQmhjSEJmYVdRdWJtRjBhWFpsSUQwOUlHOXdMa2RzYjJKaGJDNWpkWEp5Wlc1MFgyRndjR3hwWTJGMGFXOXVYMmxrTG1sa0xDQWljSEp2YjJZZ2JtOTBJSFpoYkdsa0lHWnZjaUIwYUdseklHRndjQ0lLSUNBZ0lHUnBaeUF6Q2lBZ0lDQmtkWEFLSUNBZ0lHSjBiMmtLSUNBZ0lHZHNiMkpoYkNCRGRYSnlaVzUwUVhCd2JHbGpZWFJwYjI1SlJBb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJ3Y205dlppQnViM1FnZG1Gc2FXUWdabTl5SUhSb2FYTWdZWEJ3Q2lBZ0lDQXZMeUJCYkdkdlVHRjVUM0poWTJ4bExuQjVPakUzT1FvZ0lDQWdMeThnY0dGNWJXVnVkRjlwWkM1dVlYUnBkbVV1WW5sMFpYTWdLd29nSUNBZ1pHbG5JREV4Q2lBZ0lDQmtkWEFLSUNBZ0lHTnZkbVZ5SURNS0lDQWdJR1Y0ZEhKaFkzUWdNaUF3Q2lBZ0lDQXZMeUJCYkdkdlVHRjVUM0poWTJ4bExuQjVPakUzTnkweE56Z0tJQ0FnSUM4dklFSjVkR1Z6S0dJaVRWZ2lLU0FyQ2lBZ0lDQXZMeUJDZVhSbGN5aFFVazlQUmw5UVVrVkdTVmdwSUNzS0lDQWdJSEIxYzJoaWVYUmxjeUF3ZURSa05UZzBNVFpqTmpjMlpqVXdOakUzT1ROaE56WXpNVE5oQ2lBZ0lDQXZMeUJCYkdkdlVHRjVUM0poWTJ4bExuQjVPakUzTnkweE56a0tJQ0FnSUM4dklFSjVkR1Z6S0dJaVRWZ2lLU0FyQ2lBZ0lDQXZMeUJDZVhSbGN5aFFVazlQUmw5UVVrVkdTVmdwSUNzS0lDQWdJQzh2SUhCaGVXMWxiblJmYVdRdWJtRjBhWFpsTG1KNWRHVnpJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TVRnd0NpQWdJQ0F2THlCaFkzUnBiMjR1Ym1GMGFYWmxMbUo1ZEdWeklDc0tJQ0FnSUdScFp5QXhNZ29nSUNBZ1pIVndDaUFnSUNCamIzWmxjaUExQ2lBZ0lDQmxlSFJ5WVdOMElESWdNQW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hOemN0TVRnd0NpQWdJQ0F2THlCQ2VYUmxjeWhpSWsxWUlpa2dLd29nSUNBZ0x5OGdRbmwwWlhNb1VGSlBUMFpmVUZKRlJrbFlLU0FyQ2lBZ0lDQXZMeUJ3WVhsdFpXNTBYMmxrTG01aGRHbDJaUzVpZVhSbGN5QXJDaUFnSUNBdkx5QmhZM1JwYjI0dWJtRjBhWFpsTG1KNWRHVnpJQ3NLSUNBZ0lHTnZibU5oZEFvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG94T0RFS0lDQWdJQzh2SUdOMWNuSmxibU41TG01aGRHbDJaUzVpZVhSbGN5QXJDaUFnSUNCa2FXY2dNVEFLSUNBZ0lHUjFjQW9nSUNBZ1kyOTJaWElnTlFvZ0lDQWdaWGgwY21GamRDQXlJREFLSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZNVGMzTFRFNE1Rb2dJQ0FnTHk4Z1FubDBaWE1vWWlKTldDSXBJQ3NLSUNBZ0lDOHZJRUo1ZEdWektGQlNUMDlHWDFCU1JVWkpXQ2tnS3dvZ0lDQWdMeThnY0dGNWJXVnVkRjlwWkM1dVlYUnBkbVV1WW5sMFpYTWdLd29nSUNBZ0x5OGdZV04wYVc5dUxtNWhkR2wyWlM1aWVYUmxjeUFyQ2lBZ0lDQXZMeUJqZFhKeVpXNWplUzV1WVhScGRtVXVZbmwwWlhNZ0t3b2dJQ0FnWTI5dVkyRjBDaUFnSUNBdkx5QkJiR2R2VUdGNVQzSmhZMnhsTG5CNU9qRTNOeTB4T0RJS0lDQWdJQzh2SUVKNWRHVnpLR0lpVFZnaUtTQXJDaUFnSUNBdkx5QkNlWFJsY3loUVVrOVBSbDlRVWtWR1NWZ3BJQ3NLSUNBZ0lDOHZJSEJoZVcxbGJuUmZhV1F1Ym1GMGFYWmxMbUo1ZEdWeklDc0tJQ0FnSUM4dklHRmpkR2x2Ymk1dVlYUnBkbVV1WW5sMFpYTWdLd29nSUNBZ0x5OGdZM1Z5Y21WdVkza3VibUYwYVhabExtSjVkR1Z6SUNzS0lDQWdJQzh2SUdGdGIzVnVkQzVpZVhSbGN5QXJDaUFnSUNCa2FXY2dNVElLSUNBZ0lHUjFjQW9nSUNBZ1kyOTJaWElnTlFvZ0lDQWdZMjl1WTJGMENpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pFM055MHhPRE1LSUNBZ0lDOHZJRUo1ZEdWektHSWlUVmdpS1NBckNpQWdJQ0F2THlCQ2VYUmxjeWhRVWs5UFJsOVFVa1ZHU1ZncElDc0tJQ0FnSUM4dklIQmhlVzFsYm5SZmFXUXVibUYwYVhabExtSjVkR1Z6SUNzS0lDQWdJQzh2SUdGamRHbHZiaTV1WVhScGRtVXVZbmwwWlhNZ0t3b2dJQ0FnTHk4Z1kzVnljbVZ1WTNrdWJtRjBhWFpsTG1KNWRHVnpJQ3NLSUNBZ0lDOHZJR0Z0YjNWdWRDNWllWFJsY3lBckNpQWdJQ0F2THlCMGFXMWxjM1JoYlhBdVlubDBaWE1nS3dvZ0lDQWdaR2xuSURFeENpQWdJQ0JrZFhBS0lDQWdJR052ZG1WeUlEWUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hOemN0TVRnMENpQWdJQ0F2THlCQ2VYUmxjeWhpSWsxWUlpa2dLd29nSUNBZ0x5OGdRbmwwWlhNb1VGSlBUMFpmVUZKRlJrbFlLU0FyQ2lBZ0lDQXZMeUJ3WVhsdFpXNTBYMmxrTG01aGRHbDJaUzVpZVhSbGN5QXJDaUFnSUNBdkx5QmhZM1JwYjI0dWJtRjBhWFpsTG1KNWRHVnpJQ3NLSUNBZ0lDOHZJR04xY25KbGJtTjVMbTVoZEdsMlpTNWllWFJsY3lBckNpQWdJQ0F2THlCaGJXOTFiblF1WW5sMFpYTWdLd29nSUNBZ0x5OGdkR2x0WlhOMFlXMXdMbUo1ZEdWeklDc0tJQ0FnSUM4dklHRndjRjlwWkM1aWVYUmxjd29nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JqYjI1allYUUtJQ0FnSUM4dklFRnNaMjlRWVhsUGNtRmpiR1V1Y0hrNk1UZzVDaUFnSUNBdkx5QnphV2R1WVhSMWNtVXVibUYwYVhabExBb2dJQ0FnWkdsbklEZ0tJQ0FnSUdWNGRISmhZM1FnTWlBd0NpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pFNE55MHhPVEVLSUNBZ0lDOHZJSE5wWjE5MllXeHBaQ0E5SUc5d0xtVmtNalUxTVRsMlpYSnBabmxmWW1GeVpTZ0tJQ0FnSUM4dklDQWdJQ0J0WlhOellXZGxMQW9nSUNBZ0x5OGdJQ0FnSUhOcFoyNWhkSFZ5WlM1dVlYUnBkbVVzQ2lBZ0lDQXZMeUFnSUNBZ2IzSmhZMnhsWDNCMVltdGxlUzV1WVhScGRtVXNDaUFnSUNBdkx5QXBDaUFnSUNCMWJtTnZkbVZ5SURNS0lDQWdJR1ZrTWpVMU1UbDJaWEpwWm5sZlltRnlaUW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3hPVElLSUNBZ0lDOHZJR0Z6YzJWeWRDQnphV2RmZG1Gc2FXUXNJQ0pwYm5aaGJHbGtJRzl5WVdOc1pTQnphV2R1WVhSMWNtVWlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdmNtRmpiR1VnYzJsbmJtRjBkWEpsQ2lBZ0lDQXZMeUJCYkdkdlVHRjVUM0poWTJ4bExuQjVPakU1TndvZ0lDQWdMeThnY0dGNVgySnZlRjkyWVd3c0lHRnNjbVZoWkhsZmNISnZZMlZ6YzJWa0lEMGdiM0F1UW05NExtZGxkQ2hpYjNoZmEyVjVLUW9nSUNBZ1pIVndDaUFnSUNCaWIzaGZiR1Z1Q2lBZ0lDQmlkWEo1SURFS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TVRrNENpQWdJQ0F2THlCaGMzTmxjblFnYm05MElHRnNjbVZoWkhsZmNISnZZMlZ6YzJWa0xDQWljR0Y1YldWdWRDQmhiSEpsWVdSNUlIQnliMk5sYzNObFpDSUtJQ0FnSUNFS0lDQWdJR0Z6YzJWeWRDQXZMeUJ3WVhsdFpXNTBJR0ZzY21WaFpIa2djSEp2WTJWemMyVmtDaUFnSUNBdkx5QkJiR2R2VUdGNVQzSmhZMnhsTG5CNU9qSXdNQW9nSUNBZ0x5OGdiM0F1UW05NExuQjFkQ2hpYjNoZmEyVjVMQ0JDZVhSbGN5aGlJakVpS1NrS0lDQWdJR0o1ZEdWaklEUWdMeThnTUhnek1Rb2dJQ0FnWW05NFgzQjFkQW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3lNREVLSUNBZ0lDOHZJSE5sYkdZdWRHOTBZV3hmZG1WeWFXWnBaV1F1ZG1Gc2RXVWdLejBnVlVsdWREWTBLREVwQ2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1lubDBaV05mTVNBdkx5QWlkRzkwWVd4ZmRtVnlhV1pwWldRaUNpQWdJQ0JoY0hCZloyeHZZbUZzWDJkbGRGOWxlQW9nSUNBZ1lYTnpaWEowSUM4dklHTm9aV05ySUhObGJHWXVkRzkwWVd4ZmRtVnlhV1pwWldRZ1pYaHBjM1J6Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ0t3b2dJQ0FnWW5sMFpXTmZNU0F2THlBaWRHOTBZV3hmZG1WeWFXWnBaV1FpQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG95TURVdE1qRXhDaUFnSUNBdkx5QlFZWGx0Wlc1MFZtVnlhV1pwWldRb0NpQWdJQ0F2THlBZ0lDQWdjR0Y1YldWdWRGOXBaRDF3WVhsdFpXNTBYMmxrTEFvZ0lDQWdMeThnSUNBZ0lHRmpkR2x2YmoxaFkzUnBiMjRzQ2lBZ0lDQXZMeUFnSUNBZ1lXMXZkVzUwUFdGdGIzVnVkQ3dLSUNBZ0lDOHZJQ0FnSUNCamRYSnlaVzVqZVQxamRYSnlaVzVqZVN3S0lDQWdJQzh2SUNBZ0lDQjBhVzFsYzNSaGJYQTlkR2x0WlhOMFlXMXdMQW9nSUNBZ0x5OGdLUW9nSUNBZ2NIVnphR2x1ZENBeU1nb2dJQ0FnWkdsbklERTBDaUFnSUNBckNpQWdJQ0JrZFhBS0lDQWdJR2wwYjJJS0lDQWdJR1Y0ZEhKaFkzUWdOaUF5Q2lBZ0lDQndkWE5vWW5sMFpYTWdNSGd3TURFMkNpQWdJQ0J6ZDJGd0NpQWdJQ0JqYjI1allYUUtJQ0FnSUhOM1lYQUtJQ0FnSUdScFp5QXhNd29nSUNBZ0t3b2dJQ0FnYzNkaGNBb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR2wwYjJJS0lDQWdJR1Y0ZEhKaFkzUWdOaUF5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnZFc1amIzWmxjaUF6Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJQzh2SUVGc1oyOVFZWGxQY21GamJHVXVjSGs2TWpBekxUSXhNZ29nSUNBZ0x5OGdJeUJCVWtNdE1qZ2daWFpsYm5RS0lDQWdJQzh2SUdGeVl6UXVaVzFwZENnS0lDQWdJQzh2SUNBZ0lDQlFZWGx0Wlc1MFZtVnlhV1pwWldRb0NpQWdJQ0F2THlBZ0lDQWdJQ0FnSUhCaGVXMWxiblJmYVdROWNHRjViV1Z1ZEY5cFpDd0tJQ0FnSUM4dklDQWdJQ0FnSUNBZ1lXTjBhVzl1UFdGamRHbHZiaXdLSUNBZ0lDOHZJQ0FnSUNBZ0lDQWdZVzF2ZFc1MFBXRnRiM1Z1ZEN3S0lDQWdJQzh2SUNBZ0lDQWdJQ0FnWTNWeWNtVnVZM2s5WTNWeWNtVnVZM2tzQ2lBZ0lDQXZMeUFnSUNBZ0lDQWdJSFJwYldWemRHRnRjRDEwYVcxbGMzUmhiWEFzQ2lBZ0lDQXZMeUFnSUNBZ0tRb2dJQ0FnTHk4Z0tRb2dJQ0FnY0hWemFHSjVkR1Z6SURCNE56aGtOREZsTVRBZ0x5OGdiV1YwYUc5a0lDSlFZWGx0Wlc1MFZtVnlhV1pwWldRb2MzUnlhVzVuTEhOMGNtbHVaeXgxYVc1ME5qUXNjM1J5YVc1bkxIVnBiblEyTkNraUNpQWdJQ0J6ZDJGd0NpQWdJQ0JqYjI1allYUUtJQ0FnSUd4dlp3b2dJQ0FnTHk4Z1FXeG5iMUJoZVU5eVlXTnNaUzV3ZVRveE1qVXRNVEkyQ2lBZ0lDQXZMeUFqSU9LVWdPS1VnQ0IyWlhKcFpubGZjR0Y1YldWdWRDRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJQUtJQ0FnSUM4dklFQmhZbWx0WlhSb2IyUUtJQ0FnSUhCMWMyaGllWFJsY3lBd2VERTFNV1kzWXpjMU9EQUtJQ0FnSUd4dlp3b2dJQ0FnYVc1MFkxOHhJQzh2SURFS0lDQWdJSEpsZEhWeWJnb0tkbVZ5YVdaNVgzQmhlVzFsYm5SZlpXeHpaVjlpYjJSNVFETTZDaUFnSUNBdkx5QkJiR2R2VUdGNVQzSmhZMnhsTG5CNU9qRTJOQzB4TmpVS0lDQWdJQzh2SUNNZ1VISnZiMllnWm5KdmJTQjBhR1VnY0dGemREb2daVzVtYjNKalpTQjBhR1VnTlMxdGFXNTFkR1VnWm5KbGMyaHVaWE56SUhkcGJtUnZkd29nSUNBZ0x5OGdZWE56WlhKMElHOXdMa2RzYjJKaGJDNXNZWFJsYzNSZmRHbHRaWE4wWVcxd0lDMGdkR2x0WlhOMFlXMXdMbTVoZEdsMlpTQThJRlZKYm5RMk5DaFFVazlQUmw5V1FVeEpSRWxVV1Y5VFJVTlRLU3dnSW5CeWIyOW1JR1Y0Y0dseVpXUWlDaUFnSUNCbmJHOWlZV3dnVEdGMFpYTjBWR2x0WlhOMFlXMXdDaUFnSUNCemQyRndDaUFnSUNBdENpQWdJQ0J3ZFhOb2FXNTBJRE13TUFvZ0lDQWdQQW9nSUNBZ1lYTnpaWEowSUM4dklIQnliMjltSUdWNGNHbHlaV1FLSUNBZ0lHSWdkbVZ5YVdaNVgzQmhlVzFsYm5SZllXWjBaWEpmYVdaZlpXeHpaVUEwQ2dvS0x5OGdRV3huYjFCaGVVOXlZV05zWlM1QmJHZHZVR0Y1VDNKaFkyeGxMbU5vWldOclgzQmhlVzFsYm5SYmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncGphR1ZqYTE5d1lYbHRaVzUwT2dvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG95TWpZdE1qSTNDaUFnSUNBdkx5QWpJT0tVZ09LVWdDQlNaV0ZrTFc5dWJIa2dhR1ZzY0dWeWN5RGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJQUtJQ0FnSUM4dklFQmhZbWx0WlhSb2IyUW9jbVZoWkc5dWJIazlWSEoxWlNrS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURFS0lDQWdJR1IxY0FvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHVjRkSEpoWTNSZmRXbHVkREUySUM4dklHOXVJR1Z5Y205eU9pQnBiblpoYkdsa0lHRnljbUY1SUd4bGJtZDBhQ0JvWldGa1pYSUtJQ0FnSUdsdWRHTmZNaUF2THlBeUNpQWdJQ0FyQ2lBZ0lDQmthV2NnTVFvZ0lDQWdiR1Z1Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG1SNWJtRnRhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPRDRLSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZNak13Q2lBZ0lDQXZMeUJpYjNoZmRtRnNMQ0JsZUdsemRITWdQU0J2Y0M1Q2IzZ3VaMlYwS0hCaGVXMWxiblJmYVdRdWJtRjBhWFpsTG1KNWRHVnpLUW9nSUNBZ1pYaDBjbUZqZENBeUlEQUtJQ0FnSUdKdmVGOXNaVzRLSUNBZ0lHSjFjbmtnTVFvZ0lDQWdMeThnUVd4bmIxQmhlVTl5WVdOc1pTNXdlVG95TXpFS0lDQWdJQzh2SUhKbGRIVnliaUJoY21NMExrSnZiMndvWlhocGMzUnpLUW9nSUNBZ2NIVnphR0o1ZEdWeklEQjRNREFLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCMWJtTnZkbVZ5SURJS0lDQWdJSE5sZEdKcGRBb2dJQ0FnTHk4Z1FXeG5iMUJoZVU5eVlXTnNaUzV3ZVRveU1qWXRNakkzQ2lBZ0lDQXZMeUFqSU9LVWdPS1VnQ0JTWldGa0xXOXViSGtnYUdWc2NHVnljeURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSURpbElEaWxJRGlsSUFLSUNBZ0lDOHZJRUJoWW1sdFpYUm9iMlFvY21WaFpHOXViSGs5VkhKMVpTa0tJQ0FnSUdKNWRHVmpYeklnTHk4Z01IZ3hOVEZtTjJNM05Rb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDZ292THlCQmJHZHZVR0Y1VDNKaFkyeGxMa0ZzWjI5UVlYbFBjbUZqYkdVdVoyVjBYM04wWVhSelczSnZkWFJwYm1kZEtDa2dMVDRnZG05cFpEb0taMlYwWDNOMFlYUnpPZ29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3lNellLSUNBZ0lDOHZJSEpsZEhWeWJpQmhjbU0wTGxWSmJuUTJOQ2h6Wld4bUxuUnZkR0ZzWDNabGNtbG1hV1ZrTG5aaGJIVmxLUW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdKNWRHVmpYekVnTHk4Z0luUnZkR0ZzWDNabGNtbG1hV1ZrSWdvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUdGemMyVnlkQ0F2THlCamFHVmpheUJ6Wld4bUxuUnZkR0ZzWDNabGNtbG1hV1ZrSUdWNGFYTjBjd29nSUNBZ2FYUnZZZ29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3lNek1LSUNBZ0lDOHZJRUJoWW1sdFpYUm9iMlFvY21WaFpHOXViSGs5VkhKMVpTa0tJQ0FnSUdKNWRHVmpYeklnTHk4Z01IZ3hOVEZtTjJNM05Rb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDZ292THlCQmJHZHZVR0Y1VDNKaFkyeGxMa0ZzWjI5UVlYbFBjbUZqYkdVdVoyVjBYMjl5WVdOc1pWOWpiM1Z1ZEZ0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNtZGxkRjl2Y21GamJHVmZZMjkxYm5RNkNpQWdJQ0F2THlCQmJHZHZVR0Y1VDNKaFkyeGxMbkI1T2pJME1Rb2dJQ0FnTHk4Z2NtVjBkWEp1SUdGeVl6UXVWVWx1ZERZMEtITmxiR1l1YjNKaFkyeGxYMk52ZFc1MExuWmhiSFZsS1FvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHSjVkR1ZqWHpBZ0x5OGdJbTl5WVdOc1pWOWpiM1Z1ZENJS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMFgyVjRDaUFnSUNCaGMzTmxjblFnTHk4Z1kyaGxZMnNnYzJWc1ppNXZjbUZqYkdWZlkyOTFiblFnWlhocGMzUnpDaUFnSUNCcGRHOWlDaUFnSUNBdkx5QkJiR2R2VUdGNVQzSmhZMnhsTG5CNU9qSXpPQW9nSUNBZ0x5OGdRR0ZpYVcxbGRHaHZaQ2h5WldGa2IyNXNlVDFVY25WbEtRb2dJQ0FnWW5sMFpXTmZNaUF2THlBd2VERTFNV1kzWXpjMUNpQWdJQ0J6ZDJGd0NpQWdJQ0JqYjI1allYUUtJQ0FnSUd4dlp3b2dJQ0FnYVc1MFkxOHhJQzh2SURFS0lDQWdJSEpsZEhWeWJnb0tDaTh2SUVGc1oyOVFZWGxQY21GamJHVXVRV3huYjFCaGVVOXlZV05zWlM1aFpHMXBibHR5YjNWMGFXNW5YU2dwSUMwK0lIWnZhV1E2Q21Ga2JXbHVPZ29nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3lORGdLSUNBZ0lDOHZJRzl3TGxSNGJpNXpaVzVrWlhJZ1BUMGdiM0F1UjJ4dlltRnNMbU55WldGMGIzSmZZV1JrY21WemN3b2dJQ0FnZEhodUlGTmxibVJsY2dvZ0lDQWdaMnh2WW1Gc0lFTnlaV0YwYjNKQlpHUnlaWE56Q2lBZ0lDQTlQUW9nSUNBZ0x5OGdRV3huYjFCaGVVOXlZV05zWlM1d2VUb3lORGN0TWpRNUNpQWdJQ0F2THlCaGMzTmxjblFnS0FvZ0lDQWdMeThnSUNBZ0lHOXdMbFI0Ymk1elpXNWtaWElnUFQwZ2IzQXVSMnh2WW1Gc0xtTnlaV0YwYjNKZllXUmtjbVZ6Y3dvZ0lDQWdMeThnS1N3Z0ltOXViSGtnWTNKbFlYUnZjaUJqWVc0Z2RYQmtZWFJsTDJSbGJHVjBaU0lLSUNBZ0lHRnpjMlZ5ZENBdkx5QnZibXg1SUdOeVpXRjBiM0lnWTJGdUlIVndaR0YwWlM5a1pXeGxkR1VLSUNBZ0lDOHZJRUZzWjI5UVlYbFBjbUZqYkdVdWNIazZNalF6TFRJME5Bb2dJQ0FnTHk4Z0l5RGlsSURpbElBZ1FXUnRhVzRnNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBNHBTQTRwU0E0cFNBQ2lBZ0lDQXZMeUJBWVdKcGJXVjBhRzlrS0dGc2JHOTNYMkZqZEdsdmJuTTlXeUpWY0dSaGRHVkJjSEJzYVdOaGRHbHZiaUlzSUNKRVpXeGxkR1ZCY0hCc2FXTmhkR2x2YmlKZEtRb2dJQ0FnYVc1MFkxOHhJQzh2SURFS0lDQWdJSEpsZEhWeWJnbz0iLCJjbGVhciI6IkkzQnlZV2R0WVNCMlpYSnphVzl1SURFeENpTndjbUZuYldFZ2RIbHdaWFJ5WVdOcklHWmhiSE5sQ2dvdkx5QmhiR2R2Y0hrdVlYSmpOQzVCVWtNMFEyOXVkSEpoWTNRdVkyeGxZWEpmYzNSaGRHVmZjSEp2WjNKaGJTZ3BJQzArSUhWcGJuUTJORG9LYldGcGJqb0tJQ0FnSUhCMWMyaHBiblFnTVFvZ0lDQWdjbVYwZFhKdUNnPT0ifSwiYnl0ZUNvZGUiOnsiYXBwcm92YWwiOiJDeUFFQUFFQ0NDWUZERzl5WVdOc1pWOWpiM1Z1ZEE1MGIzUmhiRjkyWlhKcFptbGxaQVFWSDN4MUNtMXBibDloYlc5MWJuUUJNWUFFMEVPVWN6WWFBSTRCQUdjeEdSUkVNUmhCQUZDQ0NnVEJKRXpWQkR3aU9JY0ViRTllMWdTZ3g3ZlZCUHpCWldFRS8rYnFXUVJZZForaUJLUzE2bTBFOHVzcE5nVE9UcjFaTmhvQWpnb0FRQUJVQUg0QXJnRFdBUFlBQVFJbkFrY0NVZ0FqUTRBRWpuazFqVFlhQUk0QkFBOEFJekVaa0lFd0dqRVlFRVJDQWo0MkdnRkpJbGtrQ0VzQkZSSkVWd0lBRllFZ0VrUXBJbWNvSW1jcmdXUm5JME0yR2dGSkZTVVNSREVBTWdrU1JCY3JUR2NqUXpZYUFVa2lXU1FJU3dFVkVrUXhBRElKRWtRaUtHVkVGRVJYQWdCSkZZRWdFa1FuQkw4b0kyY2pRellhQVVraVdTUUlTd0VWRWtReEFESUpFa1JYQWdCSkZZRWdFa1JKdlVVQkZFUW5CTDhpS0dWRUl3Z29UR2NqUXpZYUFVa2lXU1FJU3dFVkVrUXhBRElKRWtRaUtHVkVTU01OUkV4WEFnQzhSQ01KS0V4bkkwTTJHZ0ZKSWxra0NFc0JGUkpFVndJQXZVVUJnQUVBSWs4Q1ZDcE1VTEFqUXpZYUFVY0NJbGtrQ0V3VlNVOENFa1EyR2dKSEFpSlpKQWhNRlVsUEFoSkVOaG9EUndJVkpSSkVOaG9FU1U0Q1NTSlpKQWhNRlJKRU5ob0ZTVTRDU1JVbEVrUTJHZ1pKVGdNVkpSSkVOaG9IU1U0RFNTSlpKQWhNRlJKRU5ob0lTVTREU1NKWkpBaE1GUkpFVEJjaUsyVkVEMFFYU1RJSERVRUFxaklIQ1lFZURrUkxBVmNDQUVtOVJRRkVTd05KRnpJSUVrUkxDMGxPQTFjQ0FJQU5UVmhCYkdkdlVHRjVPbll4T2tzQlVFc01TVTRGVndJQVVFc0tTVTRGVndJQVVFc01TVTRGVUVzTFNVNEdVRThDVUVzSVZ3SUFUd09FUkVtOVJRRVVSQ2NFdnlJcFpVUWpDQ2xNWjRFV1N3NElTUlpYQmdLQUFnQVdURkJNU3cwSVRFOENVRXdXVndZQ1VFeFFUd05RVHdKUVRGQ0FCSGpVSGhCTVVMQ0FCUlVmZkhXQXNDTkRNZ2RNQ1lHc0FneEVRdjlSTmhvQlNTSlpKQWhMQVJVU1JGY0NBTDFGQVlBQkFDSlBBbFFxVEZDd0kwTWlLV1ZFRmlwTVVMQWpReUlvWlVRV0treFFzQ05ETVFBeUNSSkVJME09IiwiY2xlYXIiOiJDNEVCUXc9PSJ9LCJjb21waWxlckluZm8iOnsiY29tcGlsZXIiOiJwdXlhIiwiY29tcGlsZXJWZXJzaW9uIjp7Im1ham9yIjo1LCJtaW5vciI6OCwicGF0Y2giOjEsImNvbW1pdEhhc2giOm51bGx9fSwiZXZlbnRzIjpbeyJuYW1lIjoiUGF5bWVudFZlcmlmaWVkIiwiZGVzYyI6IkFSQy0yOCBldmVudCBlbWl0dGVkIG9uIGV2ZXJ5IHN1Y2Nlc3NmdWwgcGF5bWVudCB2ZXJpZmljYXRpb24uIiwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InBheW1lbnRfaWQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJhY3Rpb24iLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJhbW91bnQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJjdXJyZW5jeSIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InRpbWVzdGFtcCIsImRlc2MiOm51bGx9XX1dLCJ0ZW1wbGF0ZVZhcmlhYmxlcyI6e30sInNjcmF0Y2hWYXJpYWJsZXMiOnt9fQ==";
    }

}

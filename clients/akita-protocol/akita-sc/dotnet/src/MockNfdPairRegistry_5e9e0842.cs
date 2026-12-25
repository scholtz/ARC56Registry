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

namespace Arc56.Generated.akita_protocol.akita_sc.MockNfdPairRegistry_5e9e0842
{


    //
    // Test-only registry with two explicit valid name/app ID pairs. Named apart from
    //`mocks/nfd/contract.algo.ts`'s `MockNfdRegistry`: generated clients share one flat SDK directory.
    //
    public class MockNfdPairRegistryProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public MockNfdPairRegistryProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
            public class Constraints : AVMObjectType
            {
                public ulong SegmentPlatformCostInUsd { get; set; }

                public ulong SegmentPlatformCostInAlgo { get; set; }

                public ulong MaxYearsAllowed { get; set; }

                public Algorand.Address TreasuryAddress { get; set; }

                public ulong ExpiredAuctionDuration { get; set; }

                public ulong ExpiredStartingPrice { get; set; }

                public ulong MaxMintCarryCost { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vSegmentPlatformCostInUsd = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vSegmentPlatformCostInUsd.From(SegmentPlatformCostInUsd);
                    ret.AddRange(vSegmentPlatformCostInUsd.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vSegmentPlatformCostInAlgo = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vSegmentPlatformCostInAlgo.From(SegmentPlatformCostInAlgo);
                    ret.AddRange(vSegmentPlatformCostInAlgo.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMaxYearsAllowed = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vMaxYearsAllowed.From(MaxYearsAllowed);
                    ret.AddRange(vMaxYearsAllowed.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vTreasuryAddress = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vTreasuryAddress.From(TreasuryAddress);
                    ret.AddRange(vTreasuryAddress.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vExpiredAuctionDuration = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vExpiredAuctionDuration.From(ExpiredAuctionDuration);
                    ret.AddRange(vExpiredAuctionDuration.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vExpiredStartingPrice = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vExpiredStartingPrice.From(ExpiredStartingPrice);
                    ret.AddRange(vExpiredStartingPrice.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMaxMintCarryCost = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vMaxMintCarryCost.From(MaxMintCarryCost);
                    ret.AddRange(vMaxMintCarryCost.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static Constraints Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new Constraints();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vSegmentPlatformCostInUsd = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vSegmentPlatformCostInUsd.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueSegmentPlatformCostInUsd = vSegmentPlatformCostInUsd.ToValue();
                    if (valueSegmentPlatformCostInUsd is ulong vSegmentPlatformCostInUsdValue) { ret.SegmentPlatformCostInUsd = vSegmentPlatformCostInUsdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vSegmentPlatformCostInAlgo = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vSegmentPlatformCostInAlgo.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueSegmentPlatformCostInAlgo = vSegmentPlatformCostInAlgo.ToValue();
                    if (valueSegmentPlatformCostInAlgo is ulong vSegmentPlatformCostInAlgoValue) { ret.SegmentPlatformCostInAlgo = vSegmentPlatformCostInAlgoValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMaxYearsAllowed = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vMaxYearsAllowed.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueMaxYearsAllowed = vMaxYearsAllowed.ToValue();
                    if (valueMaxYearsAllowed is ulong vMaxYearsAllowedValue) { ret.MaxYearsAllowed = vMaxYearsAllowedValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vTreasuryAddress = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vTreasuryAddress.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueTreasuryAddress = vTreasuryAddress.ToValue();
                    if (valueTreasuryAddress is Algorand.Address vTreasuryAddressValue) { ret.TreasuryAddress = vTreasuryAddressValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vExpiredAuctionDuration = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vExpiredAuctionDuration.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueExpiredAuctionDuration = vExpiredAuctionDuration.ToValue();
                    if (valueExpiredAuctionDuration is ulong vExpiredAuctionDurationValue) { ret.ExpiredAuctionDuration = vExpiredAuctionDurationValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vExpiredStartingPrice = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vExpiredStartingPrice.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueExpiredStartingPrice = vExpiredStartingPrice.ToValue();
                    if (valueExpiredStartingPrice is ulong vExpiredStartingPriceValue) { ret.ExpiredStartingPrice = vExpiredStartingPriceValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMaxMintCarryCost = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vMaxMintCarryCost.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueMaxMintCarryCost = vMaxMintCarryCost.ToValue();
                    if (valueMaxMintCarryCost is ulong vMaxMintCarryCostValue) { ret.MaxMintCarryCost = vMaxMintCarryCostValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as Constraints);
                }
                public bool Equals(Constraints? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(Constraints left, Constraints right)
                {
                    return EqualityComparer<Constraints>.Default.Equals(left, right);
                }
                public static bool operator !=(Constraints left, Constraints right)
                {
                    return !(left == right);
                }

            }

        }

        ///<summary>
        ///
        ///</summary>
        public async Task Create(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 76, 92, 97, 186 };

            var result = await base.CallApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Create_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 76, 92, 97, 186 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="firstName"> </param>
        /// <param name="firstAppId"> </param>
        /// <param name="secondName"> </param>
        /// <param name="secondAppId"> </param>
        public async Task Configure(string firstName, ulong firstAppId, string secondName, ulong secondAppId, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 13, 38, 157, 115 };
            var firstNameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); firstNameAbi.From(firstName);
            var firstAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); firstAppIdAbi.From(firstAppId);
            var secondNameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); secondNameAbi.From(secondName);
            var secondAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); secondAppIdAbi.From(secondAppId);

            var result = await base.CallApp(new List<object> { abiHandle, firstNameAbi, firstAppIdAbi, secondNameAbi, secondAppIdAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Configure_Transactions(string firstName, ulong firstAppId, string secondName, ulong secondAppId, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 13, 38, 157, 115 };
            var firstNameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); firstNameAbi.From(firstName);
            var firstAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); firstAppIdAbi.From(firstAppId);
            var secondNameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); secondNameAbi.From(secondName);
            var secondAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); secondAppIdAbi.From(secondAppId);

            return await base.MakeTransactionList(new List<object> { abiHandle, firstNameAbi, firstAppIdAbi, secondNameAbi, secondAppIdAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///One microAlgo a cent, and nothing costs less than 500.
        ///</summary>
        /// <param name="usdCost"> </param>
        public async Task<ulong> UsdInMicroAlgo(ulong usdCost, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 161, 104, 8, 1 };
            var usdCostAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); usdCostAbi.From(usdCost);

            var result = await base.CallApp(new List<object> { abiHandle, usdCostAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToUInt64(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> UsdInMicroAlgo_Transactions(ulong usdCost, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 161, 104, 8, 1 };
            var usdCostAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); usdCostAbi.From(usdCost);

            return await base.MakeTransactionList(new List<object> { abiHandle, usdCostAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        public async Task<Structs.Constraints> GetConstraints(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 112, 59, 140, 231 };

            var result = await base.CallApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            return Structs.Constraints.Parse(lastLogBytes.Skip(4).ToArray());

        }

        public async Task<List<Transaction>> GetConstraints_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 112, 59, 140, 231 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="nfdName"> </param>
        /// <param name="nfdAppId"> </param>
        public async Task<bool> IsValidNfdAppId(string nfdName, ulong nfdAppId, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 75, 226, 47, 198 };
            var nfdNameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nfdNameAbi.From(nfdName);
            var nfdAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); nfdAppIdAbi.From(nfdAppId);

            var result = await base.CallApp(new List<object> { abiHandle, nfdNameAbi, nfdAppIdAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.Bool();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToBoolean(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> IsValidNfdAppId_Transactions(string nfdName, ulong nfdAppId, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 75, 226, 47, 198 };
            var nfdNameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nfdNameAbi.From(nfdName);
            var nfdAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); nfdAppIdAbi.From(nfdAppId);

            return await base.MakeTransactionList(new List<object> { abiHandle, nfdNameAbi, nfdAppIdAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiTW9ja05mZFBhaXJSZWdpc3RyeSIsImRlc2MiOiJUZXN0LW9ubHkgcmVnaXN0cnkgd2l0aCB0d28gZXhwbGljaXQgdmFsaWQgbmFtZS9hcHAgSUQgcGFpcnMuIE5hbWVkIGFwYXJ0IGZyb21cbmBtb2Nrcy9uZmQvY29udHJhY3QuYWxnby50c2AncyBgTW9ja05mZFJlZ2lzdHJ5YDogZ2VuZXJhdGVkIGNsaWVudHMgc2hhcmUgb25lIGZsYXQgU0RLIGRpcmVjdG9yeS4iLCJuZXR3b3JrcyI6e30sInN0cnVjdHMiOnsiQ29uc3RyYWludHMiOlt7Im5hbWUiOiJzZWdtZW50UGxhdGZvcm1Db3N0SW5Vc2QiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoic2VnbWVudFBsYXRmb3JtQ29zdEluQWxnbyIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJtYXhZZWFyc0FsbG93ZWQiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoidHJlYXN1cnlBZGRyZXNzIiwidHlwZSI6ImFkZHJlc3MifSx7Im5hbWUiOiJleHBpcmVkQXVjdGlvbkR1cmF0aW9uIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6ImV4cGlyZWRTdGFydGluZ1ByaWNlIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6Im1heE1pbnRDYXJyeUNvc3QiLCJ0eXBlIjoidWludDY0In1dfSwiTWV0aG9kcyI6W3sibmFtZSI6ImNyZWF0ZSIsImRlc2MiOm51bGwsImFyZ3MiOltdLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOlsiTm9PcCJdLCJjYWxsIjpbXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJjb25maWd1cmUiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmlyc3ROYW1lIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaXJzdEFwcElkIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJzZWNvbmROYW1lIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJzZWNvbmRBcHBJZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJ1c2RJbk1pY3JvQWxnbyIsImRlc2MiOiJPbmUgbWljcm9BbGdvIGEgY2VudCwgYW5kIG5vdGhpbmcgY29zdHMgbGVzcyB0aGFuIDUwMC4iLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoidXNkQ29zdCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6ImdldENvbnN0cmFpbnRzIiwiZGVzYyI6bnVsbCwiYXJncyI6W10sInJldHVybnMiOnsidHlwZSI6Iih1aW50NjQsdWludDY0LHVpbnQ2NCxhZGRyZXNzLHVpbnQ2NCx1aW50NjQsdWludDY0KSIsInN0cnVjdCI6IkNvbnN0cmFpbnRzIiwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiaXNWYWxpZE5mZEFwcElkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6Im5mZE5hbWUiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6Im5mZEFwcElkIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6ImJvb2wiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19XSwic3RhdGUiOnsic2NoZW1hIjp7Imdsb2JhbCI6eyJpbnRzIjo0LCJieXRlcyI6Mn0sImxvY2FsIjp7ImludHMiOjAsImJ5dGVzIjowfX0sImtleXMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9fSwibWFwcyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH19fSwiYmFyZUFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6W119LCJzb3VyY2VJbmZvIjp7ImFwcHJvdmFsIjp7InNvdXJjZUluZm8iOlt7InBjIjpbMzMxXSwiZXJyb3JNZXNzYWdlIjoiRVJSOmVyck5vdENyZWF0b3IiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlszOTcsNDExLDQxOSw0MjksNDM5XSwiZXJyb3JNZXNzYWdlIjoiY2hlY2sgR2xvYmFsU3RhdGUgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjU4LDI4MywzNjldLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIGFycmF5IGxlbmd0aCBoZWFkZXIiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyNjUsMjkwLDM3Nl0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBhcmM0LmR5bmFtaWNfYXJyYXk8YXJjNC51aW50OD4iLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyNzYsMzAxLDM1NiwzODhdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC51aW50NjQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9XSwicGNPZmZzZXRNZXRob2QiOiJub25lIn0sImNsZWFyIjp7InNvdXJjZUluZm8iOltdLCJwY09mZnNldE1ldGhvZCI6Im5vbmUifX0sInNvdXJjZSI6eyJhcHByb3ZhbCI6IkkzQnlZV2R0WVNCMlpYSnphVzl1SURFeENpTndjbUZuYldFZ2RIbHdaWFJ5WVdOcklHWmhiSE5sQ2dvdkx5QkFZV3huYjNKaGJtUm1iM1Z1WkdGMGFXOXVMMkZzWjI5eVlXNWtMWFI1Y0dWelkzSnBjSFF2WVhKak5DOXBibVJsZUM1a0xuUnpPanBEYjI1MGNtRmpkQzVoY0hCeWIzWmhiRkJ5YjJkeVlXMG9LU0F0UGlCMWFXNTBOalE2Q20xaGFXNDZDaUFnSUNCcGJuUmpZbXh2WTJzZ01DQXhJRGdnTWdvZ0lDQWdZbmwwWldOaWJHOWpheUFpWm1seWMzUk9ZVzFsSWlBaVptbHljM1JCY0hCSlpDSWdJbk5sWTI5dVpFNWhiV1VpSUNKelpXTnZibVJCY0hCSlpDSWdJbU5vWldOclEyOTFiblFpSUNKc1lYTjBRMmhsWTJ0bFpDSWdNSGd4TlRGbU4yTTNOUW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyMXZZMnR6TDI1bVpDMXlaV2RwYzNSeWVTOXRiMk5yTG1Gc1oyOHVkSE02TVRjS0lDQWdJQzh2SUdWNGNHOXlkQ0JqYkdGemN5Qk5iMk5yVG1aa1VHRnBjbEpsWjJsemRISjVJR1Y0ZEdWdVpITWdRMjl1ZEhKaFkzUWdld29nSUNBZ2RIaHVJRTl1UTI5dGNHeGxkR2x2YmdvZ0lDQWdJUW9nSUNBZ1lYTnpaWEowQ2lBZ0lDQjBlRzRnUVhCd2JHbGpZWFJwYjI1SlJBb2dJQ0FnWW5vZ2JXRnBibDlqY21WaGRHVmZUbTlQY0VBNENpQWdJQ0J3ZFhOb1lubDBaWE56SURCNE1HUXlOamxrTnpNZ01IaGhNVFk0TURnd01TQXdlRGN3TTJJNFkyVTNJREI0TkdKbE1qSm1ZellnTHk4Z2JXVjBhRzlrSUNKamIyNW1hV2QxY21Vb2MzUnlhVzVuTEhWcGJuUTJOQ3h6ZEhKcGJtY3NkV2x1ZERZMEtYWnZhV1FpTENCdFpYUm9iMlFnSW5WelpFbHVUV2xqY205QmJHZHZLSFZwYm5RMk5DbDFhVzUwTmpRaUxDQnRaWFJvYjJRZ0ltZGxkRU52Ym5OMGNtRnBiblJ6S0Nrb2RXbHVkRFkwTEhWcGJuUTJOQ3gxYVc1ME5qUXNZV1JrY21WemN5eDFhVzUwTmpRc2RXbHVkRFkwTEhWcGJuUTJOQ2tpTENCdFpYUm9iMlFnSW1selZtRnNhV1JPWm1SQmNIQkpaQ2h6ZEhKcGJtY3NkV2x1ZERZMEtXSnZiMndpQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF3Q2lBZ0lDQnRZWFJqYUNCamIyNW1hV2QxY21VZ2RYTmtTVzVOYVdOeWIwRnNaMjhnYldGcGJsOW5aWFJEYjI1emRISmhhVzUwYzE5eWIzVjBaVUExSUdselZtRnNhV1JPWm1SQmNIQkpaQW9nSUNBZ1pYSnlDZ3B0WVdsdVgyZGxkRU52Ym5OMGNtRnBiblJ6WDNKdmRYUmxRRFU2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZiVzlqYTNNdmJtWmtMWEpsWjJsemRISjVMMjF2WTJzdVlXeG5ieTUwY3pvMU13b2dJQ0FnTHk4Z1oyVjBRMjl1YzNSeVlXbHVkSE1vS1RvZ1EyOXVjM1J5WVdsdWRITWdld29nSUNBZ2NIVnphR0o1ZEdWeklHSmhjMlV6TWloRFZWQllXVFZKUVVGQlFVRkJRVUZCUVVneVFVRkJRVUZCUVVGQlFVRlFWVUZCUVVGQlFVRkJRVUZCUWtsQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVKWlFVRkJRVUZCUVVKSFJWZFJRVUZCUVVGQlFVRkJVVkZQTmtFcENpQWdJQ0JzYjJjS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQnlaWFIxY200S0NtMWhhVzVmWTNKbFlYUmxYMDV2VDNCQU9Eb0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5dGIyTnJjeTl1Wm1RdGNtVm5hWE4wY25rdmJXOWpheTVoYkdkdkxuUnpPakUzQ2lBZ0lDQXZMeUJsZUhCdmNuUWdZMnhoYzNNZ1RXOWphMDVtWkZCaGFYSlNaV2RwYzNSeWVTQmxlSFJsYm1SeklFTnZiblJ5WVdOMElIc0tJQ0FnSUhCMWMyaGllWFJsY3lBd2VEUmpOV00yTVdKaElDOHZJRzFsZEdodlpDQWlZM0psWVhSbEtDbDJiMmxrSWdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTUFvZ0lDQWdiV0YwWTJnZ1kzSmxZWFJsQ2lBZ0lDQmxjbklLQ2dvdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem82VFc5amEwNW1aRkJoYVhKU1pXZHBjM1J5ZVM1amNtVmhkR1ZiY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwamNtVmhkR1U2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZiVzlqYTNNdmJtWmtMWEpsWjJsemRISjVMMjF2WTJzdVlXeG5ieTUwY3pveE9Bb2dJQ0FnTHk4Z1ptbHljM1JPWVcxbElEMGdSMnh2WW1Gc1UzUmhkR1U4YzNSeWFXNW5QaWg3SUd0bGVUb2dKMlpwY25OMFRtRnRaU2NnZlNrS0lDQWdJR0o1ZEdWalh6QWdMeThnSW1acGNuTjBUbUZ0WlNJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qSTNDaUFnSUNBdkx5QjBhR2x6TG1acGNuTjBUbUZ0WlM1MllXeDFaU0E5SUNjbkNpQWdJQ0J3ZFhOb1lubDBaWE1nSWlJS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6b3hPUW9nSUNBZ0x5OGdabWx5YzNSQmNIQkpaQ0E5SUVkc2IySmhiRk4wWVhSbFBIVnBiblEyTkQ0b2V5QnJaWGs2SUNkbWFYSnpkRUZ3Y0Vsa0p5QjlLUW9nSUNBZ1lubDBaV05mTVNBdkx5QWlabWx5YzNSQmNIQkpaQ0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXRiMk5yY3k5dVptUXRjbVZuYVhOMGNua3ZiVzlqYXk1aGJHZHZMblJ6T2pJNENpQWdJQ0F2THlCMGFHbHpMbVpwY25OMFFYQndTV1F1ZG1Gc2RXVWdQU0F3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXRiMk5yY3k5dVptUXRjbVZuYVhOMGNua3ZiVzlqYXk1aGJHZHZMblJ6T2pJd0NpQWdJQ0F2THlCelpXTnZibVJPWVcxbElEMGdSMnh2WW1Gc1UzUmhkR1U4YzNSeWFXNW5QaWg3SUd0bGVUb2dKM05sWTI5dVpFNWhiV1VuSUgwcENpQWdJQ0JpZVhSbFkxOHlJQzh2SUNKelpXTnZibVJPWVcxbElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDIxdlkydHpMMjVtWkMxeVpXZHBjM1J5ZVM5dGIyTnJMbUZzWjI4dWRITTZNamtLSUNBZ0lDOHZJSFJvYVhNdWMyVmpiMjVrVG1GdFpTNTJZV3gxWlNBOUlDY25DaUFnSUNCd2RYTm9ZbmwwWlhNZ0lpSUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem95TVFvZ0lDQWdMeThnYzJWamIyNWtRWEJ3U1dRZ1BTQkhiRzlpWVd4VGRHRjBaVHgxYVc1ME5qUStLSHNnYTJWNU9pQW5jMlZqYjI1a1FYQndTV1FuSUgwcENpQWdJQ0JpZVhSbFkxOHpJQzh2SUNKelpXTnZibVJCY0hCSlpDSUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5dGIyTnJjeTl1Wm1RdGNtVm5hWE4wY25rdmJXOWpheTVoYkdkdkxuUnpPak13Q2lBZ0lDQXZMeUIwYUdsekxuTmxZMjl1WkVGd2NFbGtMblpoYkhWbElEMGdNQW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem95TWdvZ0lDQWdMeThnWTJobFkydERiM1Z1ZENBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZGphR1ZqYTBOdmRXNTBKeUI5S1FvZ0lDQWdZbmwwWldNZ05DQXZMeUFpWTJobFkydERiM1Z1ZENJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qTXhDaUFnSUNBdkx5QjBhR2x6TG1Ob1pXTnJRMjkxYm5RdWRtRnNkV1VnUFNBd0NpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qSXpDaUFnSUNBdkx5QnNZWE4wUTJobFkydGxaRUZ3Y0Vsa0lEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMnhoYzNSRGFHVmphMlZrSnlCOUtRb2dJQ0FnWW5sMFpXTWdOU0F2THlBaWJHRnpkRU5vWldOclpXUWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem96TWdvZ0lDQWdMeThnZEdocGN5NXNZWE4wUTJobFkydGxaRUZ3Y0Vsa0xuWmhiSFZsSUQwZ01Bb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6b3lOUW9nSUNBZ0x5OGdRR0ZpYVcxbGRHaHZaQ2g3SUc5dVEzSmxZWFJsT2lBbmNtVnhkV2x5WlNjZ2ZTa0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDZ292THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6bzZUVzlqYTA1bVpGQmhhWEpTWldkcGMzUnllUzVqYjI1bWFXZDFjbVZiY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwamIyNW1hV2QxY21VNkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6b3pOUzAwTUFvZ0lDQWdMeThnWTI5dVptbG5kWEpsS0FvZ0lDQWdMeThnSUNCbWFYSnpkRTVoYldVNklITjBjbWx1Wnl3S0lDQWdJQzh2SUNBZ1ptbHljM1JCY0hCSlpEb2dkV2x1ZERZMExBb2dJQ0FnTHk4Z0lDQnpaV052Ym1ST1lXMWxPaUJ6ZEhKcGJtY3NDaUFnSUNBdkx5QWdJSE5sWTI5dVpFRndjRWxrT2lCMWFXNTBOalFzQ2lBZ0lDQXZMeUFwT2lCMmIybGtJSHNLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREVLSUNBZ0lHUjFjQW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdWNGRISmhZM1JmZFdsdWRERTJJQzh2SUc5dUlHVnljbTl5T2lCcGJuWmhiR2xrSUdGeWNtRjVJR3hsYm1kMGFDQm9aV0ZrWlhJS0lDQWdJR2x1ZEdOZk15QXZMeUF5Q2lBZ0lDQXJDaUFnSUNCa2FXY2dNUW9nSUNBZ2JHVnVDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMbVI1Ym1GdGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9ENEtJQ0FnSUdWNGRISmhZM1FnTWlBd0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeUNpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdhVzUwWTE4eUlDOHZJRGdLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1ZFdsdWREWTBDaUFnSUNCaWRHOXBDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXpDaUFnSUNCa2RYQUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JsZUhSeVlXTjBYM1ZwYm5ReE5pQXZMeUJ2YmlCbGNuSnZjam9nYVc1MllXeHBaQ0JoY25KaGVTQnNaVzVuZEdnZ2FHVmhaR1Z5Q2lBZ0lDQnBiblJqWHpNZ0x5OGdNZ29nSUNBZ0t3b2dJQ0FnWkdsbklERUtJQ0FnSUd4bGJnb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNWtlVzVoYldsalgyRnljbUY1UEdGeVl6UXVkV2x1ZERnK0NpQWdJQ0JsZUhSeVlXTjBJRElnTUFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTkFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTWlBdkx5QTRDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMblZwYm5RMk5Bb2dJQ0FnWW5SdmFRb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDIxdlkydHpMMjVtWkMxeVpXZHBjM1J5ZVM5dGIyTnJMbUZzWjI4dWRITTZOREVLSUNBZ0lDOHZJR3h2WjJkbFpFRnpjMlZ5ZENoVWVHNHVjMlZ1WkdWeUlEMDlQU0JIYkc5aVlXd3VZM0psWVhSdmNrRmtaSEpsYzNNc0lDZGxjbkpPYjNSRGNtVmhkRzl5SnlrS0lDQWdJSFI0YmlCVFpXNWtaWElLSUNBZ0lHZHNiMkpoYkNCRGNtVmhkRzl5UVdSa2NtVnpjd29nSUNBZ1BUMEtJQ0FnSUdKdWVpQmpiMjVtYVdkMWNtVmZZV1owWlhKZllYTnpaWEowUURNS0lDQWdJSEIxYzJoaWVYUmxjeUFpUlZKU09tVnljazV2ZEVOeVpXRjBiM0lpQ2lBZ0lDQnNiMmNLSUNBZ0lHVnljaUF2THlCRlVsSTZaWEp5VG05MFEzSmxZWFJ2Y2dvS1kyOXVabWxuZFhKbFgyRm1kR1Z5WDJGemMyVnlkRUF6T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMjF2WTJ0ekwyNW1aQzF5WldkcGMzUnllUzl0YjJOckxtRnNaMjh1ZEhNNk1UZ0tJQ0FnSUM4dklHWnBjbk4wVG1GdFpTQTlJRWRzYjJKaGJGTjBZWFJsUEhOMGNtbHVaejRvZXlCclpYazZJQ2RtYVhKemRFNWhiV1VuSUgwcENpQWdJQ0JpZVhSbFkxOHdJQzh2SUNKbWFYSnpkRTVoYldVaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6bzBNZ29nSUNBZ0x5OGdkR2hwY3k1bWFYSnpkRTVoYldVdWRtRnNkV1VnUFNCbWFYSnpkRTVoYldVS0lDQWdJSFZ1WTI5MlpYSWdOQW9nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXRiMk5yY3k5dVptUXRjbVZuYVhOMGNua3ZiVzlqYXk1aGJHZHZMblJ6T2pFNUNpQWdJQ0F2THlCbWFYSnpkRUZ3Y0Vsa0lEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMlpwY25OMFFYQndTV1FuSUgwcENpQWdJQ0JpZVhSbFkxOHhJQzh2SUNKbWFYSnpkRUZ3Y0Vsa0lnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDIxdlkydHpMMjVtWkMxeVpXZHBjM1J5ZVM5dGIyTnJMbUZzWjI4dWRITTZORE1LSUNBZ0lDOHZJSFJvYVhNdVptbHljM1JCY0hCSlpDNTJZV3gxWlNBOUlHWnBjbk4wUVhCd1NXUUtJQ0FnSUhWdVkyOTJaWElnTXdvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qSXdDaUFnSUNBdkx5QnpaV052Ym1ST1lXMWxJRDBnUjJ4dlltRnNVM1JoZEdVOGMzUnlhVzVuUGloN0lHdGxlVG9nSjNObFkyOXVaRTVoYldVbklIMHBDaUFnSUNCaWVYUmxZMTh5SUM4dklDSnpaV052Ym1ST1lXMWxJZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyMXZZMnR6TDI1bVpDMXlaV2RwYzNSeWVTOXRiMk5yTG1Gc1oyOHVkSE02TkRRS0lDQWdJQzh2SUhSb2FYTXVjMlZqYjI1a1RtRnRaUzUyWVd4MVpTQTlJSE5sWTI5dVpFNWhiV1VLSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5dGIyTnJjeTl1Wm1RdGNtVm5hWE4wY25rdmJXOWpheTVoYkdkdkxuUnpPakl4Q2lBZ0lDQXZMeUJ6WldOdmJtUkJjSEJKWkNBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZHpaV052Ym1SQmNIQkpaQ2NnZlNrS0lDQWdJR0o1ZEdWalh6TWdMeThnSW5ObFkyOXVaRUZ3Y0Vsa0lnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDIxdlkydHpMMjVtWkMxeVpXZHBjM1J5ZVM5dGIyTnJMbUZzWjI4dWRITTZORFVLSUNBZ0lDOHZJSFJvYVhNdWMyVmpiMjVrUVhCd1NXUXVkbUZzZFdVZ1BTQnpaV052Ym1SQmNIQkpaQW9nSUNBZ2MzZGhjQW9nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXRiMk5yY3k5dVptUXRjbVZuYVhOMGNua3ZiVzlqYXk1aGJHZHZMblJ6T2pNMUxUUXdDaUFnSUNBdkx5QmpiMjVtYVdkMWNtVW9DaUFnSUNBdkx5QWdJR1pwY25OMFRtRnRaVG9nYzNSeWFXNW5MQW9nSUNBZ0x5OGdJQ0JtYVhKemRFRndjRWxrT2lCMWFXNTBOalFzQ2lBZ0lDQXZMeUFnSUhObFkyOXVaRTVoYldVNklITjBjbWx1Wnl3S0lDQWdJQzh2SUNBZ2MyVmpiMjVrUVhCd1NXUTZJSFZwYm5RMk5Dd0tJQ0FnSUM4dklDazZJSFp2YVdRZ2V3b2dJQ0FnYVc1MFkxOHhJQzh2SURFS0lDQWdJSEpsZEhWeWJnb0tDaTh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qcE5iMk5yVG1aa1VHRnBjbEpsWjJsemRISjVMblZ6WkVsdVRXbGpjbTlCYkdkdlczSnZkWFJwYm1kZEtDa2dMVDRnZG05cFpEb0tkWE5rU1c1TmFXTnliMEZzWjI4NkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6bzBPUW9nSUNBZ0x5OGdkWE5rU1c1TmFXTnliMEZzWjI4b2RYTmtRMjl6ZERvZ2RXbHVkRFkwS1RvZ2RXbHVkRFkwSUhzS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURFS0lDQWdJR1IxY0FvZ0lDQWdiR1Z1Q2lBZ0lDQnBiblJqWHpJZ0x5OGdPQW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzUxYVc1ME5qUUtJQ0FnSUdKNWRHVmpJRFlnTHk4Z01IZ3hOVEZtTjJNM05Rb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDZ292THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6bzZUVzlqYTA1bVpGQmhhWEpTWldkcGMzUnllUzVwYzFaaGJHbGtUbVprUVhCd1NXUmJjbTkxZEdsdVoxMG9LU0F0UGlCMmIybGtPZ3BwYzFaaGJHbGtUbVprUVhCd1NXUTZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem8yTlFvZ0lDQWdMeThnYVhOV1lXeHBaRTVtWkVGd2NFbGtLRzVtWkU1aGJXVTZJSE4wY21sdVp5d2dibVprUVhCd1NXUTZJSFZwYm5RMk5DazZJR0p2YjJ4bFlXNGdld29nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNUW9nSUNBZ1pIVndDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnWlhoMGNtRmpkRjkxYVc1ME1UWWdMeThnYjI0Z1pYSnliM0k2SUdsdWRtRnNhV1FnWVhKeVlYa2diR1Z1WjNSb0lHaGxZV1JsY2dvZ0lDQWdhVzUwWTE4eklDOHZJRElLSUNBZ0lDc0tJQ0FnSUdScFp5QXhDaUFnSUNCc1pXNEtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVaSGx1WVcxcFkxOWhjbkpoZVR4aGNtTTBMblZwYm5RNFBnb2dJQ0FnWlhoMGNtRmpkQ0F5SURBS0lDQWdJR1IxY0FvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTWdvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTWlBdkx5QTRDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMblZwYm5RMk5Bb2dJQ0FnWW5SdmFRb2dJQ0FnWkhWd0NpQWdJQ0JqYjNabGNpQXlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem8yTmdvZ0lDQWdMeThnZEdocGN5NWphR1ZqYTBOdmRXNTBMblpoYkhWbElDczlJREVLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem95TWdvZ0lDQWdMeThnWTJobFkydERiM1Z1ZENBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZGphR1ZqYTBOdmRXNTBKeUI5S1FvZ0lDQWdZbmwwWldNZ05DQXZMeUFpWTJobFkydERiM1Z1ZENJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qWTJDaUFnSUNBdkx5QjBhR2x6TG1Ob1pXTnJRMjkxYm5RdWRtRnNkV1VnS3owZ01Rb2dJQ0FnWVhCd1gyZHNiMkpoYkY5blpYUmZaWGdLSUNBZ0lHRnpjMlZ5ZENBdkx5QmphR1ZqYXlCSGJHOWlZV3hUZEdGMFpTQmxlR2x6ZEhNS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQXJDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem95TWdvZ0lDQWdMeThnWTJobFkydERiM1Z1ZENBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZGphR1ZqYTBOdmRXNTBKeUI5S1FvZ0lDQWdZbmwwWldNZ05DQXZMeUFpWTJobFkydERiM1Z1ZENJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qWTJDaUFnSUNBdkx5QjBhR2x6TG1Ob1pXTnJRMjkxYm5RdWRtRnNkV1VnS3owZ01Rb2dJQ0FnYzNkaGNBb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5dGIyTnJjeTl1Wm1RdGNtVm5hWE4wY25rdmJXOWpheTVoYkdkdkxuUnpPakl6Q2lBZ0lDQXZMeUJzWVhOMFEyaGxZMnRsWkVGd2NFbGtJRDBnUjJ4dlltRnNVM1JoZEdVOGRXbHVkRFkwUGloN0lHdGxlVG9nSjJ4aGMzUkRhR1ZqYTJWa0p5QjlLUW9nSUNBZ1lubDBaV01nTlNBdkx5QWliR0Z6ZEVOb1pXTnJaV1FpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZiVzlqYTNNdmJtWmtMWEpsWjJsemRISjVMMjF2WTJzdVlXeG5ieTUwY3pvMk53b2dJQ0FnTHk4Z2RHaHBjeTVzWVhOMFEyaGxZMnRsWkVGd2NFbGtMblpoYkhWbElEMGdibVprUVhCd1NXUUtJQ0FnSUhOM1lYQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem8zTUFvZ0lDQWdMeThnS0c1bVpFNWhiV1VnUFQwOUlIUm9hWE11Wm1seWMzUk9ZVzFsTG5aaGJIVmxJQ1ltSUc1bVpFRndjRWxrSUQwOVBTQjBhR2x6TG1acGNuTjBRWEJ3U1dRdWRtRnNkV1VwSUh4OENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMjF2WTJ0ekwyNW1aQzF5WldkcGMzUnllUzl0YjJOckxtRnNaMjh1ZEhNNk1UZ0tJQ0FnSUM4dklHWnBjbk4wVG1GdFpTQTlJRWRzYjJKaGJGTjBZWFJsUEhOMGNtbHVaejRvZXlCclpYazZJQ2RtYVhKemRFNWhiV1VuSUgwcENpQWdJQ0JpZVhSbFkxOHdJQzh2SUNKbWFYSnpkRTVoYldVaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Ylc5amEzTXZibVprTFhKbFoybHpkSEo1TDIxdlkyc3VZV3huYnk1MGN6bzNNQW9nSUNBZ0x5OGdLRzVtWkU1aGJXVWdQVDA5SUhSb2FYTXVabWx5YzNST1lXMWxMblpoYkhWbElDWW1JRzVtWkVGd2NFbGtJRDA5UFNCMGFHbHpMbVpwY25OMFFYQndTV1F1ZG1Gc2RXVXBJSHg4Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYMmRsZEY5bGVBb2dJQ0FnWVhOelpYSjBJQzh2SUdOb1pXTnJJRWRzYjJKaGJGTjBZWFJsSUdWNGFYTjBjd29nSUNBZ1BUMEtJQ0FnSUdKNklHbHpWbUZzYVdST1ptUkJjSEJKWkY5dmNsOWpiMjUwWkVBekNpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMjF2WTJ0ekwyNW1aQzF5WldkcGMzUnllUzl0YjJOckxtRnNaMjh1ZEhNNk1Ua0tJQ0FnSUM4dklHWnBjbk4wUVhCd1NXUWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuWm1seWMzUkJjSEJKWkNjZ2ZTa0tJQ0FnSUdKNWRHVmpYekVnTHk4Z0ltWnBjbk4wUVhCd1NXUWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmJXOWphM012Ym1aa0xYSmxaMmx6ZEhKNUwyMXZZMnN1WVd4bmJ5NTBjem8zTUFvZ0lDQWdMeThnS0c1bVpFNWhiV1VnUFQwOUlIUm9hWE11Wm1seWMzUk9ZVzFsTG5aaGJIVmxJQ1ltSUc1bVpFRndjRWxrSUQwOVBTQjBhR2x6TG1acGNuTjBRWEJ3U1dRdWRtRnNkV1VwSUh4OENpQWdJQ0JoY0hCZloyeHZZbUZzWDJkbGRGOWxlQW9nSUNBZ1lYTnpaWEowSUM4dklHTm9aV05ySUVkc2IySmhiRk4wWVhSbElHVjRhWE4wY3dvZ0lDQWdaR2xuSURFS0lDQWdJRDA5Q2lBZ0lDQmlibm9nYVhOV1lXeHBaRTVtWkVGd2NFbGtYMkp2YjJ4ZmRISjFaVUExQ2dwcGMxWmhiR2xrVG1aa1FYQndTV1JmYjNKZlkyOXVkR1JBTXpvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl0YjJOcmN5OXVabVF0Y21WbmFYTjBjbmt2Ylc5amF5NWhiR2R2TG5Sek9qY3hDaUFnSUNBdkx5QW9ibVprVG1GdFpTQTlQVDBnZEdocGN5NXpaV052Ym1ST1lXMWxMblpoYkhWbElDWW1JRzVtWkVGd2NFbGtJRDA5UFNCMGFHbHpMbk5sWTI5dVpFRndjRWxrTG5aaGJIVmxLUW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5dGIyTnJjeTl1Wm1RdGNtVm5hWE4wY25rdmJXOWpheTVoYkdkdkxuUnpPakl3Q2lBZ0lDQXZMeUJ6WldOdmJtUk9ZVzFsSUQwZ1IyeHZZbUZzVTNSaGRHVThjM1J5YVc1blBpaDdJR3RsZVRvZ0ozTmxZMjl1WkU1aGJXVW5JSDBwQ2lBZ0lDQmllWFJsWTE4eUlDOHZJQ0p6WldOdmJtUk9ZVzFsSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMjF2WTJ0ekwyNW1aQzF5WldkcGMzUnllUzl0YjJOckxtRnNaMjh1ZEhNNk56RUtJQ0FnSUM4dklDaHVabVJPWVcxbElEMDlQU0IwYUdsekxuTmxZMjl1WkU1aGJXVXVkbUZzZFdVZ0ppWWdibVprUVhCd1NXUWdQVDA5SUhSb2FYTXVjMlZqYjI1a1FYQndTV1F1ZG1Gc2RXVXBDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnWkdsbklESUtJQ0FnSUQwOUNpQWdJQ0JpZWlCcGMxWmhiR2xrVG1aa1FYQndTV1JmWW05dmJGOW1ZV3h6WlVBMkNpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMjF2WTJ0ekwyNW1aQzF5WldkcGMzUnllUzl0YjJOckxtRnNaMjh1ZEhNNk1qRUtJQ0FnSUM4dklITmxZMjl1WkVGd2NFbGtJRDBnUjJ4dlltRnNVM1JoZEdVOGRXbHVkRFkwUGloN0lHdGxlVG9nSjNObFkyOXVaRUZ3Y0Vsa0p5QjlLUW9nSUNBZ1lubDBaV05mTXlBdkx5QWljMlZqYjI1a1FYQndTV1FpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZiVzlqYTNNdmJtWmtMWEpsWjJsemRISjVMMjF2WTJzdVlXeG5ieTUwY3pvM01Rb2dJQ0FnTHk4Z0tHNW1aRTVoYldVZ1BUMDlJSFJvYVhNdWMyVmpiMjVrVG1GdFpTNTJZV3gxWlNBbUppQnVabVJCY0hCSlpDQTlQVDBnZEdocGN5NXpaV052Ym1SQmNIQkpaQzUyWVd4MVpTa0tJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ1IyeHZZbUZzVTNSaGRHVWdaWGhwYzNSekNpQWdJQ0JrYVdjZ01Rb2dJQ0FnUFQwS0lDQWdJR0o2SUdselZtRnNhV1JPWm1SQmNIQkpaRjlpYjI5c1gyWmhiSE5sUURZS0NtbHpWbUZzYVdST1ptUkJjSEJKWkY5aWIyOXNYM1J5ZFdWQU5Ub0tJQ0FnSUdsdWRHTmZNU0F2THlBeENncHBjMVpoYkdsa1RtWmtRWEJ3U1dSZlltOXZiRjl0WlhKblpVQTNPZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyMXZZMnR6TDI1bVpDMXlaV2RwYzNSeWVTOXRiMk5yTG1Gc1oyOHVkSE02TmpVS0lDQWdJQzh2SUdselZtRnNhV1JPWm1SQmNIQkpaQ2h1Wm1ST1lXMWxPaUJ6ZEhKcGJtY3NJRzVtWkVGd2NFbGtPaUIxYVc1ME5qUXBPaUJpYjI5c1pXRnVJSHNLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlREF3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0J6WlhSaWFYUUtJQ0FnSUdKNWRHVmpJRFlnTHk4Z01IZ3hOVEZtTjJNM05Rb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDbWx6Vm1Gc2FXUk9abVJCY0hCSlpGOWliMjlzWDJaaGJITmxRRFk2Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1lpQnBjMVpoYkdsa1RtWmtRWEJ3U1dSZlltOXZiRjl0WlhKblpVQTNDZz09IiwiY2xlYXIiOiJJM0J5WVdkdFlTQjJaWEp6YVc5dUlERXhDaU53Y21GbmJXRWdkSGx3WlhSeVlXTnJJR1poYkhObENnb3ZMeUJBWVd4bmIzSmhibVJtYjNWdVpHRjBhVzl1TDJGc1oyOXlZVzVrTFhSNWNHVnpZM0pwY0hRdlltRnpaUzFqYjI1MGNtRmpkQzVrTG5Sek9qcENZWE5sUTI5dWRISmhZM1F1WTJ4bFlYSlRkR0YwWlZCeWIyZHlZVzBvS1NBdFBpQjFhVzUwTmpRNkNtMWhhVzQ2Q2lBZ0lDQndkWE5vYVc1MElERUtJQ0FnSUhKbGRIVnliZ289In0sImJ5dGVDb2RlIjp7ImFwcHJvdmFsIjoiQ3lBRUFBRUlBaVlIQ1dacGNuTjBUbUZ0WlFwbWFYSnpkRUZ3Y0Vsa0NuTmxZMjl1WkU1aGJXVUxjMlZqYjI1a1FYQndTV1FLWTJobFkydERiM1Z1ZEF0c1lYTjBRMmhsWTJ0bFpBUVZIM3gxTVJrVVJERVlRUUI5Z2dRRURTYWRjd1NoYUFnQkJIQTdqT2NFUytJdnhqWWFBSTRFQUlBQTRBQUJBTzhBZ0ZRVkgzeDFBQUFBQUFBQUFmUUFBQUFBQUFBQjlBQUFBQUFBQUFBVUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFIQUFBQUFBQW1KYUFBQUFBQUFBaEIzaXdJME9BQkV4Y1libzJHZ0NPQVFBQkFDaUFBR2NwSW1jcWdBQm5LeUpuSndRaVp5Y0ZJbWNqUXpZYUFVa2lXU1VJU3dFVkVrUlhBZ0EyR2dKSkZTUVNSQmMyR2dOSklsa2xDRXNCRlJKRVZ3SUFOaG9FU1JVa0VrUVhNUUF5Q1JKQUFCV0FFVVZTVWpwbGNuSk9iM1JEY21WaGRHOXlzQUFvVHdSbktVOERaeXBQQW1jclRHY2pRellhQVVrVkpCSkVKd1pNVUxBalF6WWFBVWtpV1NVSVN3RVZFa1JYQWdCSk5ob0NTUlVrRWtRWFNVNENJaWNFWlVRakNDY0VUR2NuQlV4bklpaGxSQkpCQUFvaUtXVkVTd0VTUUFBVUlpcGxSRXNDRWtFQUdTSXJaVVJMQVJKQkFBOGpnQUVBSWs4Q1ZDY0dURkN3STBNaVF2L3UiLCJjbGVhciI6IkM0RUJRdz09In0sImNvbXBpbGVySW5mbyI6eyJjb21waWxlciI6InB1eWEiLCJjb21waWxlclZlcnNpb24iOnsibWFqb3IiOjUsIm1pbm9yIjoxMCwicGF0Y2giOjEsImNvbW1pdEhhc2giOm51bGx9fSwiZXZlbnRzIjpbXSwidGVtcGxhdGVWYXJpYWJsZXMiOnt9LCJzY3JhdGNoVmFyaWFibGVzIjp7fX0=";
    }

}

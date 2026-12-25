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

namespace Arc56.Generated.akita_protocol.akita_sc.Arc58NfdRegistryMock_8cbd9059
{


    //
    // Test-only exact name/application registry used by the NFD auto-renew audit.
    //
    public class Arc58NfdRegistryMockProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public Arc58NfdRegistryMockProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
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
        ///Sets the ALGO price and the least a segment may cost.
        ///</summary>
        /// <param name="microAlgoPerCent"> </param>
        /// <param name="leastCents"> </param>
        public async Task SetPricing(ulong microAlgoPerCent, ulong leastCents, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 46, 171, 109, 39 };
            var microAlgoPerCentAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); microAlgoPerCentAbi.From(microAlgoPerCent);
            var leastCentsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); leastCentsAbi.From(leastCents);

            var result = await base.CallApp(new List<object> { abiHandle, microAlgoPerCentAbi, leastCentsAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetPricing_Transactions(ulong microAlgoPerCent, ulong leastCents, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 46, 171, 109, 39 };
            var microAlgoPerCentAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); microAlgoPerCentAbi.From(microAlgoPerCent);
            var leastCentsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); leastCentsAbi.From(leastCents);

            return await base.MakeTransactionList(new List<object> { abiHandle, microAlgoPerCentAbi, leastCentsAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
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
        /// <param name="slot"> </param>
        /// <param name="name"> </param>
        /// <param name="appId"> </param>
        /// <param name="enabled"> </param>
        public async Task Configure(ulong slot, string name, ulong appId, bool enabled, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 226, 35, 129, 129 };
            var slotAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); slotAbi.From(slot);
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var appIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); appIdAbi.From(appId);
            var enabledAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); enabledAbi.From(enabled);

            var result = await base.CallApp(new List<object> { abiHandle, slotAbi, nameAbi, appIdAbi, enabledAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Configure_Transactions(ulong slot, string name, ulong appId, bool enabled, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 226, 35, 129, 129 };
            var slotAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); slotAbi.From(slot);
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var appIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); appIdAbi.From(appId);
            var enabledAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); enabledAbi.From(enabled);

            return await base.MakeTransactionList(new List<object> { abiHandle, slotAbi, nameAbi, appIdAbi, enabledAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiQXJjNThOZmRSZWdpc3RyeU1vY2siLCJkZXNjIjoiVGVzdC1vbmx5IGV4YWN0IG5hbWUvYXBwbGljYXRpb24gcmVnaXN0cnkgdXNlZCBieSB0aGUgTkZEIGF1dG8tcmVuZXcgYXVkaXQuIiwibmV0d29ya3MiOnt9LCJzdHJ1Y3RzIjp7IkNvbnN0cmFpbnRzIjpbeyJuYW1lIjoic2VnbWVudFBsYXRmb3JtQ29zdEluVXNkIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6InNlZ21lbnRQbGF0Zm9ybUNvc3RJbkFsZ28iLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoibWF4WWVhcnNBbGxvd2VkIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6InRyZWFzdXJ5QWRkcmVzcyIsInR5cGUiOiJhZGRyZXNzIn0seyJuYW1lIjoiZXhwaXJlZEF1Y3Rpb25EdXJhdGlvbiIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJleHBpcmVkU3RhcnRpbmdQcmljZSIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJtYXhNaW50Q2FycnlDb3N0IiwidHlwZSI6InVpbnQ2NCJ9XX0sIk1ldGhvZHMiOlt7Im5hbWUiOiJjcmVhdGUiLCJkZXNjIjpudWxsLCJhcmdzIjpbXSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbIk5vT3AiXSwiY2FsbCI6W119LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic2V0UHJpY2luZyIsImRlc2MiOiJTZXRzIHRoZSBBTEdPIHByaWNlIGFuZCB0aGUgbGVhc3QgYSBzZWdtZW50IG1heSBjb3N0LiIsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJtaWNyb0FsZ29QZXJDZW50IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJsZWFzdENlbnRzIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6InVzZEluTWljcm9BbGdvIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InVzZENvc3QiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJnZXRDb25zdHJhaW50cyIsImRlc2MiOm51bGwsImFyZ3MiOltdLCJyZXR1cm5zIjp7InR5cGUiOiIodWludDY0LHVpbnQ2NCx1aW50NjQsYWRkcmVzcyx1aW50NjQsdWludDY0LHVpbnQ2NCkiLCJzdHJ1Y3QiOiJDb25zdHJhaW50cyIsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6ImNvbmZpZ3VyZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJzbG90IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJuYW1lIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJhcHBJZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYm9vbCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImVuYWJsZWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiaXNWYWxpZE5mZEFwcElkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6Im5mZE5hbWUiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6Im5mZEFwcElkIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6ImJvb2wiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19XSwic3RhdGUiOnsic2NoZW1hIjp7Imdsb2JhbCI6eyJpbnRzIjo2LCJieXRlcyI6Mn0sImxvY2FsIjp7ImludHMiOjAsImJ5dGVzIjowfX0sImtleXMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9fSwibWFwcyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH19fSwiYmFyZUFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6W119LCJzb3VyY2VJbmZvIjp7ImFwcHJvdmFsIjp7InNvdXJjZUluZm8iOlt7InBjIjpbMjU4LDI3MiwyNzYsNDQwLDQ0Nyw0NTcsNDY4LDQ3Niw0ODddLCJlcnJvck1lc3NhZ2UiOiJjaGVjayBHbG9iYWxTdGF0ZSBleGlzdHMiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlszMzUsNDE2XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBhcnJheSBsZW5ndGggaGVhZGVyIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMzY2XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQuYm9vbCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzM0Myw0MjRdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC5keW5hbWljX2FycmF5PGFyYzQudWludDg+IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjI1LDIzNCwyNTMsMzI3LDM1NSw0MzVdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC51aW50NjQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9XSwicGNPZmZzZXRNZXRob2QiOiJub25lIn0sImNsZWFyIjp7InNvdXJjZUluZm8iOltdLCJwY09mZnNldE1ldGhvZCI6Im5vbmUifX0sInNvdXJjZSI6eyJhcHByb3ZhbCI6IkkzQnlZV2R0WVNCMlpYSnphVzl1SURFeENpTndjbUZuYldFZ2RIbHdaWFJ5WVdOcklHWmhiSE5sQ2dvdkx5QkFZV3huYjNKaGJtUm1iM1Z1WkdGMGFXOXVMMkZzWjI5eVlXNWtMWFI1Y0dWelkzSnBjSFF2WVhKak5DOXBibVJsZUM1a0xuUnpPanBEYjI1MGNtRmpkQzVoY0hCeWIzWmhiRkJ5YjJkeVlXMG9LU0F0UGlCMWFXNTBOalE2Q20xaGFXNDZDaUFnSUNCcGJuUmpZbXh2WTJzZ01DQXhJRGdnTlRBd0NpQWdJQ0JpZVhSbFkySnNiMk5ySUNKdGFXTnliMTloYkdkdlgzQmxjbDlqWlc1MElpQWlabWx5YzNSZmJtRnRaU0lnSW1acGNuTjBYMkZ3Y0NJZ0ltWnBjbk4wWDJWdVlXSnNaV1FpSUNKelpXTnZibVJmYm1GdFpTSWdJbk5sWTI5dVpGOWhjSEFpSUNKelpXTnZibVJmWlc1aFlteGxaQ0lnSW14bFlYTjBYMk5sYm5SeklpQXdlREUxTVdZM1l6YzFDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TWpJS0lDQWdJQzh2SUdWNGNHOXlkQ0JqYkdGemN5QkJjbU0xT0U1bVpGSmxaMmx6ZEhKNVRXOWpheUJsZUhSbGJtUnpJRU52Ym5SeVlXTjBJSHNLSUNBZ0lIUjRiaUJQYmtOdmJYQnNaWFJwYjI0S0lDQWdJQ0VLSUNBZ0lHRnpjMlZ5ZEFvZ0lDQWdkSGh1SUVGd2NHeHBZMkYwYVc5dVNVUUtJQ0FnSUdKNklHMWhhVzVmWTNKbFlYUmxYMDV2VDNCQU9Rb2dJQ0FnY0hWemFHSjVkR1Z6Y3lBd2VESmxZV0kyWkRJM0lEQjRZVEUyT0RBNE1ERWdNSGczTUROaU9HTmxOeUF3ZUdVeU1qTTRNVGd4SURCNE5HSmxNakptWXpZZ0x5OGdiV1YwYUc5a0lDSnpaWFJRY21samFXNW5LSFZwYm5RMk5DeDFhVzUwTmpRcGRtOXBaQ0lzSUcxbGRHaHZaQ0FpZFhOa1NXNU5hV055YjBGc1oyOG9kV2x1ZERZMEtYVnBiblEyTkNJc0lHMWxkR2h2WkNBaVoyVjBRMjl1YzNSeVlXbHVkSE1vS1NoMWFXNTBOalFzZFdsdWREWTBMSFZwYm5RMk5DeGhaR1J5WlhOekxIVnBiblEyTkN4MWFXNTBOalFzZFdsdWREWTBLU0lzSUcxbGRHaHZaQ0FpWTI5dVptbG5kWEpsS0hWcGJuUTJOQ3h6ZEhKcGJtY3NkV2x1ZERZMExHSnZiMndwZG05cFpDSXNJRzFsZEdodlpDQWlhWE5XWVd4cFpFNW1aRUZ3Y0Vsa0tITjBjbWx1Wnl4MWFXNTBOalFwWW05dmJDSUtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklEQUtJQ0FnSUcxaGRHTm9JSE5sZEZCeWFXTnBibWNnZFhOa1NXNU5hV055YjBGc1oyOGdaMlYwUTI5dWMzUnlZV2x1ZEhNZ1kyOXVabWxuZFhKbElHbHpWbUZzYVdST1ptUkJjSEJKWkFvZ0lDQWdaWEp5Q2dwdFlXbHVYMk55WldGMFpWOU9iMDl3UURrNkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNaklLSUNBZ0lDOHZJR1Y0Y0c5eWRDQmpiR0Z6Y3lCQmNtTTFPRTVtWkZKbFoybHpkSEo1VFc5amF5QmxlSFJsYm1SeklFTnZiblJ5WVdOMElIc0tJQ0FnSUhCMWMyaGllWFJsY3lBd2VEUmpOV00yTVdKaElDOHZJRzFsZEdodlpDQWlZM0psWVhSbEtDbDJiMmxrSWdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTUFvZ0lDQWdiV0YwWTJnZ1kzSmxZWFJsQ2lBZ0lDQmxjbklLQ2dvdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02T2tGeVl6VTRUbVprVW1WbmFYTjBjbmxOYjJOckxtTnlaV0YwWlZ0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNtTnlaV0YwWlRvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3lNd29nSUNBZ0x5OGdabWx5YzNST1lXMWxJRDBnUjJ4dlltRnNVM1JoZEdVOGMzUnlhVzVuUGloN0lHdGxlVG9nSjJacGNuTjBYMjVoYldVbklIMHBDaUFnSUNCaWVYUmxZMTh4SUM4dklDSm1hWEp6ZEY5dVlXMWxJZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pNMENpQWdJQ0F2THlCMGFHbHpMbVpwY25OMFRtRnRaUzUyWVd4MVpTQTlJQ2NuQ2lBZ0lDQndkWE5vWW5sMFpYTWdJaUlLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1qUUtJQ0FnSUM4dklHWnBjbk4wUVhCd0lEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMlpwY25OMFgyRndjQ2NnZlNrS0lDQWdJR0o1ZEdWalh6SWdMeThnSW1acGNuTjBYMkZ3Y0NJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3pOUW9nSUNBZ0x5OGdkR2hwY3k1bWFYSnpkRUZ3Y0M1MllXeDFaU0E5SURBS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qSTFDaUFnSUNBdkx5Qm1hWEp6ZEVWdVlXSnNaV1FnUFNCSGJHOWlZV3hUZEdGMFpUeGliMjlzWldGdVBpaDdJR3RsZVRvZ0oyWnBjbk4wWDJWdVlXSnNaV1FuSUgwcENpQWdJQ0JpZVhSbFkxOHpJQzh2SUNKbWFYSnpkRjlsYm1GaWJHVmtJZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pNMkNpQWdJQ0F2THlCMGFHbHpMbVpwY25OMFJXNWhZbXhsWkM1MllXeDFaU0E5SUdaaGJITmxDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem95TmdvZ0lDQWdMeThnYzJWamIyNWtUbUZ0WlNBOUlFZHNiMkpoYkZOMFlYUmxQSE4wY21sdVp6NG9leUJyWlhrNklDZHpaV052Ym1SZmJtRnRaU2NnZlNrS0lDQWdJR0o1ZEdWaklEUWdMeThnSW5ObFkyOXVaRjl1WVcxbElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPak0zQ2lBZ0lDQXZMeUIwYUdsekxuTmxZMjl1WkU1aGJXVXVkbUZzZFdVZ1BTQW5Kd29nSUNBZ2NIVnphR0o1ZEdWeklDSWlDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pJM0NpQWdJQ0F2THlCelpXTnZibVJCY0hBZ1BTQkhiRzlpWVd4VGRHRjBaVHgxYVc1ME5qUStLSHNnYTJWNU9pQW5jMlZqYjI1a1gyRndjQ2NnZlNrS0lDQWdJR0o1ZEdWaklEVWdMeThnSW5ObFkyOXVaRjloY0hBaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNemdLSUNBZ0lDOHZJSFJvYVhNdWMyVmpiMjVrUVhCd0xuWmhiSFZsSUQwZ01Bb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNamdLSUNBZ0lDOHZJSE5sWTI5dVpFVnVZV0pzWldRZ1BTQkhiRzlpWVd4VGRHRjBaVHhpYjI5c1pXRnVQaWg3SUd0bGVUb2dKM05sWTI5dVpGOWxibUZpYkdWa0p5QjlLUW9nSUNBZ1lubDBaV01nTmlBdkx5QWljMlZqYjI1a1gyVnVZV0pzWldRaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNemtLSUNBZ0lDOHZJSFJvYVhNdWMyVmpiMjVrUlc1aFlteGxaQzUyWVd4MVpTQTlJR1poYkhObENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3lPUW9nSUNBZ0x5OGdiV2xqY205QmJHZHZVR1Z5UTJWdWRDQTlJRWRzYjJKaGJGTjBZWFJsUEhWcGJuUTJORDRvZXlCclpYazZJQ2R0YVdOeWIxOWhiR2R2WDNCbGNsOWpaVzUwSnlCOUtRb2dJQ0FnWW5sMFpXTmZNQ0F2THlBaWJXbGpjbTlmWVd4bmIxOXdaWEpmWTJWdWRDSUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem8wTUFvZ0lDQWdMeThnZEdocGN5NXRhV055YjBGc1oyOVFaWEpEWlc1MExuWmhiSFZsSUQwZ05UQXdDaUFnSUNCcGJuUmpYek1nTHk4Z05UQXdDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pNd0NpQWdJQ0F2THlCc1pXRnpkRU5sYm5SeklEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMnhsWVhOMFgyTmxiblJ6SnlCOUtRb2dJQ0FnWW5sMFpXTWdOeUF2THlBaWJHVmhjM1JmWTJWdWRITWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TkRFS0lDQWdJQzh2SUhSb2FYTXViR1ZoYzNSRFpXNTBjeTUyWVd4MVpTQTlJRFV3TUFvZ0lDQWdhVzUwWTE4eklDOHZJRFV3TUFvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3pNZ29nSUNBZ0x5OGdRR0ZpYVcxbGRHaHZaQ2g3SUc5dVEzSmxZWFJsT2lBbmNtVnhkV2x5WlNjZ2ZTa0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDZ292THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPa0Z5WXpVNFRtWmtVbVZuYVhOMGNubE5iMk5yTG5ObGRGQnlhV05wYm1kYmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncHpaWFJRY21samFXNW5PZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pRMUNpQWdJQ0F2THlCelpYUlFjbWxqYVc1bktHMXBZM0p2UVd4bmIxQmxja05sYm5RNklIVnBiblEyTkN3Z2JHVmhjM1JEWlc1MGN6b2dkV2x1ZERZMEtUb2dkbTlwWkNCN0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeENpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdhVzUwWTE4eUlDOHZJRGdLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1ZFdsdWREWTBDaUFnSUNCaWRHOXBDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXlDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHlJQzh2SURnS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdWRXbHVkRFkwQ2lBZ0lDQmlkRzlwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1qa0tJQ0FnSUM4dklHMXBZM0p2UVd4bmIxQmxja05sYm5RZ1BTQkhiRzlpWVd4VGRHRjBaVHgxYVc1ME5qUStLSHNnYTJWNU9pQW5iV2xqY205ZllXeG5iMTl3WlhKZlkyVnVkQ2NnZlNrS0lDQWdJR0o1ZEdWalh6QWdMeThnSW0xcFkzSnZYMkZzWjI5ZmNHVnlYMk5sYm5RaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZORFlLSUNBZ0lDOHZJSFJvYVhNdWJXbGpjbTlCYkdkdlVHVnlRMlZ1ZEM1MllXeDFaU0E5SUcxcFkzSnZRV3huYjFCbGNrTmxiblFLSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem96TUFvZ0lDQWdMeThnYkdWaGMzUkRaVzUwY3lBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZHNaV0Z6ZEY5alpXNTBjeWNnZlNrS0lDQWdJR0o1ZEdWaklEY2dMeThnSW14bFlYTjBYMk5sYm5Seklnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPalEzQ2lBZ0lDQXZMeUIwYUdsekxteGxZWE4wUTJWdWRITXVkbUZzZFdVZ1BTQnNaV0Z6ZEVObGJuUnpDaUFnSUNCemQyRndDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pRMUNpQWdJQ0F2THlCelpYUlFjbWxqYVc1bktHMXBZM0p2UVd4bmIxQmxja05sYm5RNklIVnBiblEyTkN3Z2JHVmhjM1JEWlc1MGN6b2dkV2x1ZERZMEtUb2dkbTlwWkNCN0NpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdjbVYwZFhKdUNnb0tMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qcEJjbU0xT0U1bVpGSmxaMmx6ZEhKNVRXOWpheTUxYzJSSmJrMXBZM0p2UVd4bmIxdHliM1YwYVc1blhTZ3BJQzArSUhadmFXUTZDblZ6WkVsdVRXbGpjbTlCYkdkdk9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPalV3Q2lBZ0lDQXZMeUIxYzJSSmJrMXBZM0p2UVd4bmJ5aDFjMlJEYjNOME9pQjFhVzUwTmpRcE9pQjFhVzUwTmpRZ2V3b2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1pQXZMeUE0Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5WcGJuUTJOQW9nSUNBZ1luUnZhUW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pVeENpQWdJQ0F2THlCeVpYUjFjbTRnZFhOa1EyOXpkQ0FxSUhSb2FYTXViV2xqY205QmJHZHZVR1Z5UTJWdWRDNTJZV3gxWlFvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveU9Rb2dJQ0FnTHk4Z2JXbGpjbTlCYkdkdlVHVnlRMlZ1ZENBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZHRhV055YjE5aGJHZHZYM0JsY2w5alpXNTBKeUI5S1FvZ0lDQWdZbmwwWldOZk1DQXZMeUFpYldsamNtOWZZV3huYjE5d1pYSmZZMlZ1ZENJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzFNUW9nSUNBZ0x5OGdjbVYwZFhKdUlIVnpaRU52YzNRZ0tpQjBhR2x6TG0xcFkzSnZRV3huYjFCbGNrTmxiblF1ZG1Gc2RXVUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ1IyeHZZbUZzVTNSaGRHVWdaWGhwYzNSekNpQWdJQ0FxQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk5UQUtJQ0FnSUM4dklIVnpaRWx1VFdsamNtOUJiR2R2S0hWelpFTnZjM1E2SUhWcGJuUTJOQ2s2SUhWcGJuUTJOQ0I3Q2lBZ0lDQnBkRzlpQ2lBZ0lDQmllWFJsWXlBNElDOHZJREI0TVRVeFpqZGpOelVLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdiRzluQ2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pwQmNtTTFPRTVtWkZKbFoybHpkSEo1VFc5amF5NW5aWFJEYjI1emRISmhhVzUwYzF0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNtZGxkRU52Ym5OMGNtRnBiblJ6T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qVTJDaUFnSUNBdkx5QnpaV2R0Wlc1MFVHeGhkR1p2Y20xRGIzTjBTVzVWYzJRNklIUm9hWE11YkdWaGMzUkRaVzUwY3k1MllXeDFaU3dLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TXpBS0lDQWdJQzh2SUd4bFlYTjBRMlZ1ZEhNZ1BTQkhiRzlpWVd4VGRHRjBaVHgxYVc1ME5qUStLSHNnYTJWNU9pQW5iR1ZoYzNSZlkyVnVkSE1uSUgwcENpQWdJQ0JpZVhSbFl5QTNJQzh2SUNKc1pXRnpkRjlqWlc1MGN5SUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem8xTmdvZ0lDQWdMeThnYzJWbmJXVnVkRkJzWVhSbWIzSnRRMjl6ZEVsdVZYTmtPaUIwYUdsekxteGxZWE4wUTJWdWRITXVkbUZzZFdVc0NpQWdJQ0JoY0hCZloyeHZZbUZzWDJkbGRGOWxlQW9nSUNBZ1lYTnpaWEowSUM4dklHTm9aV05ySUVkc2IySmhiRk4wWVhSbElHVjRhWE4wY3dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qVTNDaUFnSUNBdkx5QnpaV2R0Wlc1MFVHeGhkR1p2Y20xRGIzTjBTVzVCYkdkdk9pQjBhR2x6TG14bFlYTjBRMlZ1ZEhNdWRtRnNkV1VnS2lCMGFHbHpMbTFwWTNKdlFXeG5iMUJsY2tObGJuUXVkbUZzZFdVc0NpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qSTVDaUFnSUNBdkx5QnRhV055YjBGc1oyOVFaWEpEWlc1MElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMjFwWTNKdlgyRnNaMjlmY0dWeVgyTmxiblFuSUgwcENpQWdJQ0JpZVhSbFkxOHdJQzh2SUNKdGFXTnliMTloYkdkdlgzQmxjbDlqWlc1MElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPalUzQ2lBZ0lDQXZMeUJ6WldkdFpXNTBVR3hoZEdadmNtMURiM04wU1c1QmJHZHZPaUIwYUdsekxteGxZWE4wUTJWdWRITXVkbUZzZFdVZ0tpQjBhR2x6TG0xcFkzSnZRV3huYjFCbGNrTmxiblF1ZG1Gc2RXVXNDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnWkdsbklERUtJQ0FnSUNvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzFPUW9nSUNBZ0x5OGdkSEpsWVhOMWNubEJaR1J5WlhOek9pQkhiRzlpWVd3dWVtVnliMEZrWkhKbGMzTXNDaUFnSUNCbmJHOWlZV3dnV21WeWIwRmtaSEpsYzNNS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzFOUzAyTXdvZ0lDQWdMeThnY21WMGRYSnVJSHNLSUNBZ0lDOHZJQ0FnYzJWbmJXVnVkRkJzWVhSbWIzSnRRMjl6ZEVsdVZYTmtPaUIwYUdsekxteGxZWE4wUTJWdWRITXVkbUZzZFdVc0NpQWdJQ0F2THlBZ0lITmxaMjFsYm5SUWJHRjBabTl5YlVOdmMzUkpia0ZzWjI4NklIUm9hWE11YkdWaGMzUkRaVzUwY3k1MllXeDFaU0FxSUhSb2FYTXViV2xqY205QmJHZHZVR1Z5UTJWdWRDNTJZV3gxWlN3S0lDQWdJQzh2SUNBZ2JXRjRXV1ZoY25OQmJHeHZkMlZrT2lBeU1Dd0tJQ0FnSUM4dklDQWdkSEpsWVhOMWNubEJaR1J5WlhOek9pQkhiRzlpWVd3dWVtVnliMEZrWkhKbGMzTXNDaUFnSUNBdkx5QWdJR1Y0Y0dseVpXUkJkV04wYVc5dVJIVnlZWFJwYjI0NklESTRMQW9nSUNBZ0x5OGdJQ0JsZUhCcGNtVmtVM1JoY25ScGJtZFFjbWxqWlRvZ01UQmZNREF3WHpBd01Dd0tJQ0FnSUM4dklDQWdiV0Y0VFdsdWRFTmhjbko1UTI5emREb2dNbDh4TmpSZk5qQXdMQW9nSUNBZ0x5OGdmUW9nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JwZEc5aUNpQWdJQ0IxYm1OdmRtVnlJRElLSUNBZ0lHbDBiMklLSUNBZ0lHTnZibU5oZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qVTRDaUFnSUNBdkx5QnRZWGhaWldGeWMwRnNiRzkzWldRNklESXdMQW9nSUNBZ2NIVnphR2x1ZENBeU1Bb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPalUxTFRZekNpQWdJQ0F2THlCeVpYUjFjbTRnZXdvZ0lDQWdMeThnSUNCelpXZHRaVzUwVUd4aGRHWnZjbTFEYjNOMFNXNVZjMlE2SUhSb2FYTXViR1ZoYzNSRFpXNTBjeTUyWVd4MVpTd0tJQ0FnSUM4dklDQWdjMlZuYldWdWRGQnNZWFJtYjNKdFEyOXpkRWx1UVd4bmJ6b2dkR2hwY3k1c1pXRnpkRU5sYm5SekxuWmhiSFZsSUNvZ2RHaHBjeTV0YVdOeWIwRnNaMjlRWlhKRFpXNTBMblpoYkhWbExBb2dJQ0FnTHk4Z0lDQnRZWGhaWldGeWMwRnNiRzkzWldRNklESXdMQW9nSUNBZ0x5OGdJQ0IwY21WaGMzVnllVUZrWkhKbGMzTTZJRWRzYjJKaGJDNTZaWEp2UVdSa2NtVnpjeXdLSUNBZ0lDOHZJQ0FnWlhod2FYSmxaRUYxWTNScGIyNUVkWEpoZEdsdmJqb2dNamdzQ2lBZ0lDQXZMeUFnSUdWNGNHbHlaV1JUZEdGeWRHbHVaMUJ5YVdObE9pQXhNRjh3TURCZk1EQXdMQW9nSUNBZ0x5OGdJQ0J0WVhoTmFXNTBRMkZ5Y25sRGIzTjBPaUF5WHpFMk5GODJNREFzQ2lBZ0lDQXZMeUI5Q2lBZ0lDQnBkRzlpQ2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPall3Q2lBZ0lDQXZMeUJsZUhCcGNtVmtRWFZqZEdsdmJrUjFjbUYwYVc5dU9pQXlPQ3dLSUNBZ0lIQjFjMmhwYm5RZ01qZ0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem8xTlMwMk13b2dJQ0FnTHk4Z2NtVjBkWEp1SUhzS0lDQWdJQzh2SUNBZ2MyVm5iV1Z1ZEZCc1lYUm1iM0p0UTI5emRFbHVWWE5rT2lCMGFHbHpMbXhsWVhOMFEyVnVkSE11ZG1Gc2RXVXNDaUFnSUNBdkx5QWdJSE5sWjIxbGJuUlFiR0YwWm05eWJVTnZjM1JKYmtGc1oyODZJSFJvYVhNdWJHVmhjM1JEWlc1MGN5NTJZV3gxWlNBcUlIUm9hWE11YldsamNtOUJiR2R2VUdWeVEyVnVkQzUyWVd4MVpTd0tJQ0FnSUM4dklDQWdiV0Y0V1dWaGNuTkJiR3h2ZDJWa09pQXlNQ3dLSUNBZ0lDOHZJQ0FnZEhKbFlYTjFjbmxCWkdSeVpYTnpPaUJIYkc5aVlXd3VlbVZ5YjBGa1pISmxjM01zQ2lBZ0lDQXZMeUFnSUdWNGNHbHlaV1JCZFdOMGFXOXVSSFZ5WVhScGIyNDZJREk0TEFvZ0lDQWdMeThnSUNCbGVIQnBjbVZrVTNSaGNuUnBibWRRY21salpUb2dNVEJmTURBd1h6QXdNQ3dLSUNBZ0lDOHZJQ0FnYldGNFRXbHVkRU5oY25KNVEyOXpkRG9nTWw4eE5qUmZOakF3TEFvZ0lDQWdMeThnZlFvZ0lDQWdhWFJ2WWdvZ0lDQWdZMjl1WTJGMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZOakVLSUNBZ0lDOHZJR1Y0Y0dseVpXUlRkR0Z5ZEdsdVoxQnlhV05sT2lBeE1GOHdNREJmTURBd0xBb2dJQ0FnY0hWemFHbHVkQ0F4TURBd01EQXdNQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pVMUxUWXpDaUFnSUNBdkx5QnlaWFIxY200Z2V3b2dJQ0FnTHk4Z0lDQnpaV2R0Wlc1MFVHeGhkR1p2Y20xRGIzTjBTVzVWYzJRNklIUm9hWE11YkdWaGMzUkRaVzUwY3k1MllXeDFaU3dLSUNBZ0lDOHZJQ0FnYzJWbmJXVnVkRkJzWVhSbWIzSnRRMjl6ZEVsdVFXeG5iem9nZEdocGN5NXNaV0Z6ZEVObGJuUnpMblpoYkhWbElDb2dkR2hwY3k1dGFXTnliMEZzWjI5UVpYSkRaVzUwTG5aaGJIVmxMQW9nSUNBZ0x5OGdJQ0J0WVhoWlpXRnljMEZzYkc5M1pXUTZJREl3TEFvZ0lDQWdMeThnSUNCMGNtVmhjM1Z5ZVVGa1pISmxjM002SUVkc2IySmhiQzU2WlhKdlFXUmtjbVZ6Y3l3S0lDQWdJQzh2SUNBZ1pYaHdhWEpsWkVGMVkzUnBiMjVFZFhKaGRHbHZiam9nTWpnc0NpQWdJQ0F2THlBZ0lHVjRjR2x5WldSVGRHRnlkR2x1WjFCeWFXTmxPaUF4TUY4d01EQmZNREF3TEFvZ0lDQWdMeThnSUNCdFlYaE5hVzUwUTJGeWNubERiM04wT2lBeVh6RTJORjgyTURBc0NpQWdJQ0F2THlCOUNpQWdJQ0JwZEc5aUNpQWdJQ0JqYjI1allYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem8yTWdvZ0lDQWdMeThnYldGNFRXbHVkRU5oY25KNVEyOXpkRG9nTWw4eE5qUmZOakF3TEFvZ0lDQWdjSFZ6YUdsdWRDQXlNVFkwTmpBd0NpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZOVFV0TmpNS0lDQWdJQzh2SUhKbGRIVnliaUI3Q2lBZ0lDQXZMeUFnSUhObFoyMWxiblJRYkdGMFptOXliVU52YzNSSmJsVnpaRG9nZEdocGN5NXNaV0Z6ZEVObGJuUnpMblpoYkhWbExBb2dJQ0FnTHk4Z0lDQnpaV2R0Wlc1MFVHeGhkR1p2Y20xRGIzTjBTVzVCYkdkdk9pQjBhR2x6TG14bFlYTjBRMlZ1ZEhNdWRtRnNkV1VnS2lCMGFHbHpMbTFwWTNKdlFXeG5iMUJsY2tObGJuUXVkbUZzZFdVc0NpQWdJQ0F2THlBZ0lHMWhlRmxsWVhKelFXeHNiM2RsWkRvZ01qQXNDaUFnSUNBdkx5QWdJSFJ5WldGemRYSjVRV1JrY21WemN6b2dSMnh2WW1Gc0xucGxjbTlCWkdSeVpYTnpMQW9nSUNBZ0x5OGdJQ0JsZUhCcGNtVmtRWFZqZEdsdmJrUjFjbUYwYVc5dU9pQXlPQ3dLSUNBZ0lDOHZJQ0FnWlhod2FYSmxaRk4wWVhKMGFXNW5VSEpwWTJVNklERXdYekF3TUY4d01EQXNDaUFnSUNBdkx5QWdJRzFoZUUxcGJuUkRZWEp5ZVVOdmMzUTZJREpmTVRZMFh6WXdNQ3dLSUNBZ0lDOHZJSDBLSUNBZ0lHbDBiMklLSUNBZ0lHTnZibU5oZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qVTBDaUFnSUNBdkx5Qm5aWFJEYjI1emRISmhhVzUwY3lncE9pQkRiMjV6ZEhKaGFXNTBjeUI3Q2lBZ0lDQmllWFJsWXlBNElDOHZJREI0TVRVeFpqZGpOelVLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdiRzluQ2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pwQmNtTTFPRTVtWkZKbFoybHpkSEo1VFc5amF5NWpiMjVtYVdkMWNtVmJjbTkxZEdsdVoxMG9LU0F0UGlCMmIybGtPZ3BqYjI1bWFXZDFjbVU2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk5qWUtJQ0FnSUM4dklHTnZibVpwWjNWeVpTaHpiRzkwT2lCMWFXNTBOalFzSUc1aGJXVTZJSE4wY21sdVp5d2dZWEJ3U1dRNklIVnBiblEyTkN3Z1pXNWhZbXhsWkRvZ1ltOXZiR1ZoYmlrNklIWnZhV1FnZXdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTWlBdkx5QTRDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMblZwYm5RMk5Bb2dJQ0FnWW5SdmFRb2dJQ0FnWkhWd0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeUNpQWdJQ0JrZFhBS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQmxlSFJ5WVdOMFgzVnBiblF4TmlBdkx5QnZiaUJsY25KdmNqb2dhVzUyWVd4cFpDQmhjbkpoZVNCc1pXNW5kR2dnYUdWaFpHVnlDaUFnSUNCd2RYTm9hVzUwSURJS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQnNaVzRLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ1pYaDBjbUZqZENBeUlEQUtJQ0FnSUhOM1lYQUtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklETUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6SWdMeThnT0FvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1MWFXNTBOalFLSUNBZ0lHSjBiMmtLSUNBZ0lHTnZkbVZ5SURJS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURRS0lDQWdJR1IxY0FvZ0lDQWdiR1Z1Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVpYjI5c0NpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdaMlYwWW1sMENpQWdJQ0J6ZDJGd0NpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZOamNLSUNBZ0lDOHZJR2xtSUNoemJHOTBJRDA5UFNBd0tTQjdDaUFnSUNCaWJub2dZMjl1Wm1sbmRYSmxYMlZzYzJWZlltOWtlVUF6Q2lBZ0lDQjFibU52ZG1WeUlETUtJQ0FnSUhCdmNBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakl6Q2lBZ0lDQXZMeUJtYVhKemRFNWhiV1VnUFNCSGJHOWlZV3hUZEdGMFpUeHpkSEpwYm1jK0tIc2dhMlY1T2lBblptbHljM1JmYm1GdFpTY2dmU2tLSUNBZ0lHSjVkR1ZqWHpFZ0x5OGdJbVpwY25OMFgyNWhiV1VpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk5qZ0tJQ0FnSUM4dklIUm9hWE11Wm1seWMzUk9ZVzFsTG5aaGJIVmxJRDBnYm1GdFpRb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qSTBDaUFnSUNBdkx5Qm1hWEp6ZEVGd2NDQTlJRWRzYjJKaGJGTjBZWFJsUEhWcGJuUTJORDRvZXlCclpYazZJQ2RtYVhKemRGOWhjSEFuSUgwcENpQWdJQ0JpZVhSbFkxOHlJQzh2SUNKbWFYSnpkRjloY0hBaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZOamtLSUNBZ0lDOHZJSFJvYVhNdVptbHljM1JCY0hBdWRtRnNkV1VnUFNCaGNIQkpaQW9nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakkxQ2lBZ0lDQXZMeUJtYVhKemRFVnVZV0pzWldRZ1BTQkhiRzlpWVd4VGRHRjBaVHhpYjI5c1pXRnVQaWg3SUd0bGVUb2dKMlpwY25OMFgyVnVZV0pzWldRbklIMHBDaUFnSUNCaWVYUmxZMTh6SUM4dklDSm1hWEp6ZEY5bGJtRmliR1ZrSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qY3dDaUFnSUNBdkx5QjBhR2x6TG1acGNuTjBSVzVoWW14bFpDNTJZV3gxWlNBOUlHVnVZV0pzWldRS0lDQWdJSE4zWVhBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENncGpiMjVtYVdkMWNtVmZZV1owWlhKZmFXWmZaV3h6WlVBME9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPalkyQ2lBZ0lDQXZMeUJqYjI1bWFXZDFjbVVvYzJ4dmREb2dkV2x1ZERZMExDQnVZVzFsT2lCemRISnBibWNzSUdGd2NFbGtPaUIxYVc1ME5qUXNJR1Z1WVdKc1pXUTZJR0p2YjJ4bFlXNHBPaUIyYjJsa0lIc0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDbU52Ym1acFozVnlaVjlsYkhObFgySnZaSGxBTXpvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzNNZ29nSUNBZ0x5OGdZWE56WlhKMEtITnNiM1FnUFQwOUlERXBDaUFnSUNCMWJtTnZkbVZ5SURNS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1qWUtJQ0FnSUM4dklITmxZMjl1WkU1aGJXVWdQU0JIYkc5aVlXeFRkR0YwWlR4emRISnBibWMrS0hzZ2EyVjVPaUFuYzJWamIyNWtYMjVoYldVbklIMHBDaUFnSUNCaWVYUmxZeUEwSUM4dklDSnpaV052Ym1SZmJtRnRaU0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvM013b2dJQ0FnTHk4Z2RHaHBjeTV6WldOdmJtUk9ZVzFsTG5aaGJIVmxJRDBnYm1GdFpRb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qSTNDaUFnSUNBdkx5QnpaV052Ym1SQmNIQWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuYzJWamIyNWtYMkZ3Y0NjZ2ZTa0tJQ0FnSUdKNWRHVmpJRFVnTHk4Z0luTmxZMjl1WkY5aGNIQWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TnpRS0lDQWdJQzh2SUhSb2FYTXVjMlZqYjI1a1FYQndMblpoYkhWbElEMGdZWEJ3U1dRS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveU9Bb2dJQ0FnTHk4Z2MyVmpiMjVrUlc1aFlteGxaQ0E5SUVkc2IySmhiRk4wWVhSbFBHSnZiMnhsWVc0K0tIc2dhMlY1T2lBbmMyVmpiMjVrWDJWdVlXSnNaV1FuSUgwcENpQWdJQ0JpZVhSbFl5QTJJQzh2SUNKelpXTnZibVJmWlc1aFlteGxaQ0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvM05Rb2dJQ0FnTHk4Z2RHaHBjeTV6WldOdmJtUkZibUZpYkdWa0xuWmhiSFZsSUQwZ1pXNWhZbXhsWkFvZ0lDQWdjM2RoY0FvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJR0lnWTI5dVptbG5kWEpsWDJGbWRHVnlYMmxtWDJWc2MyVkFOQW9LQ2k4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem82UVhKak5UaE9abVJTWldkcGMzUnllVTF2WTJzdWFYTldZV3hwWkU1bVpFRndjRWxrVzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS2FYTldZV3hwWkU1bVpFRndjRWxrT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qYzVDaUFnSUNBdkx5QnBjMVpoYkdsa1RtWmtRWEJ3U1dRb2JtWmtUbUZ0WlRvZ2MzUnlhVzVuTENCdVptUkJjSEJKWkRvZ2RXbHVkRFkwS1RvZ1ltOXZiR1ZoYmlCN0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeENpQWdJQ0JrZFhBS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQmxlSFJ5WVdOMFgzVnBiblF4TmlBdkx5QnZiaUJsY25KdmNqb2dhVzUyWVd4cFpDQmhjbkpoZVNCc1pXNW5kR2dnYUdWaFpHVnlDaUFnSUNCd2RYTm9hVzUwSURJS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQnNaVzRLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ1pYaDBjbUZqZENBeUlEQUtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklESUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6SWdMeThnT0FvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1MWFXNTBOalFLSUNBZ0lHSjBiMmtLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNE1Rb2dJQ0FnTHk4Z0tIUm9hWE11Wm1seWMzUkZibUZpYkdWa0xuWmhiSFZsSUNZbUlHNW1aRTVoYldVZ1BUMDlJSFJvYVhNdVptbHljM1JPWVcxbExuWmhiSFZsSUNZbUlHNW1aRUZ3Y0Vsa0lEMDlQU0IwYUdsekxtWnBjbk4wUVhCd0xuWmhiSFZsS1NCOGZBb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3lOUW9nSUNBZ0x5OGdabWx5YzNSRmJtRmliR1ZrSUQwZ1IyeHZZbUZzVTNSaGRHVThZbTl2YkdWaGJqNG9leUJyWlhrNklDZG1hWEp6ZEY5bGJtRmliR1ZrSnlCOUtRb2dJQ0FnWW5sMFpXTmZNeUF2THlBaVptbHljM1JmWlc1aFlteGxaQ0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNE1Rb2dJQ0FnTHk4Z0tIUm9hWE11Wm1seWMzUkZibUZpYkdWa0xuWmhiSFZsSUNZbUlHNW1aRTVoYldVZ1BUMDlJSFJvYVhNdVptbHljM1JPWVcxbExuWmhiSFZsSUNZbUlHNW1aRUZ3Y0Vsa0lEMDlQU0IwYUdsekxtWnBjbk4wUVhCd0xuWmhiSFZsS1NCOGZBb2dJQ0FnWVhCd1gyZHNiMkpoYkY5blpYUmZaWGdLSUNBZ0lHRnpjMlZ5ZENBdkx5QmphR1ZqYXlCSGJHOWlZV3hUZEdGMFpTQmxlR2x6ZEhNS0lDQWdJR0o2SUdselZtRnNhV1JPWm1SQmNIQkpaRjl2Y2w5amIyNTBaRUEwQ2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pJekNpQWdJQ0F2THlCbWFYSnpkRTVoYldVZ1BTQkhiRzlpWVd4VGRHRjBaVHh6ZEhKcGJtYytLSHNnYTJWNU9pQW5abWx5YzNSZmJtRnRaU2NnZlNrS0lDQWdJR0o1ZEdWalh6RWdMeThnSW1acGNuTjBYMjVoYldVaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPREVLSUNBZ0lDOHZJQ2gwYUdsekxtWnBjbk4wUlc1aFlteGxaQzUyWVd4MVpTQW1KaUJ1Wm1ST1lXMWxJRDA5UFNCMGFHbHpMbVpwY25OMFRtRnRaUzUyWVd4MVpTQW1KaUJ1Wm1SQmNIQkpaQ0E5UFQwZ2RHaHBjeTVtYVhKemRFRndjQzUyWVd4MVpTa2dmSHdLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2dSMnh2WW1Gc1UzUmhkR1VnWlhocGMzUnpDaUFnSUNCa2FXY2dNZ29nSUNBZ1BUMEtJQ0FnSUdKNklHbHpWbUZzYVdST1ptUkJjSEJKWkY5dmNsOWpiMjUwWkVBMENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qSTBDaUFnSUNBdkx5Qm1hWEp6ZEVGd2NDQTlJRWRzYjJKaGJGTjBZWFJsUEhWcGJuUTJORDRvZXlCclpYazZJQ2RtYVhKemRGOWhjSEFuSUgwcENpQWdJQ0JpZVhSbFkxOHlJQzh2SUNKbWFYSnpkRjloY0hBaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPREVLSUNBZ0lDOHZJQ2gwYUdsekxtWnBjbk4wUlc1aFlteGxaQzUyWVd4MVpTQW1KaUJ1Wm1ST1lXMWxJRDA5UFNCMGFHbHpMbVpwY25OMFRtRnRaUzUyWVd4MVpTQW1KaUJ1Wm1SQmNIQkpaQ0E5UFQwZ2RHaHBjeTVtYVhKemRFRndjQzUyWVd4MVpTa2dmSHdLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2dSMnh2WW1Gc1UzUmhkR1VnWlhocGMzUnpDaUFnSUNCa2FXY2dNUW9nSUNBZ1BUMEtJQ0FnSUdKdWVpQnBjMVpoYkdsa1RtWmtRWEJ3U1dSZlltOXZiRjkwY25WbFFEY0tDbWx6Vm1Gc2FXUk9abVJCY0hCSlpGOXZjbDlqYjI1MFpFQTBPZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pneUNpQWdJQ0F2THlBb2RHaHBjeTV6WldOdmJtUkZibUZpYkdWa0xuWmhiSFZsSUNZbUlHNW1aRTVoYldVZ1BUMDlJSFJvYVhNdWMyVmpiMjVrVG1GdFpTNTJZV3gxWlNBbUppQnVabVJCY0hCSlpDQTlQVDBnZEdocGN5NXpaV052Ym1SQmNIQXVkbUZzZFdVcENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qSTRDaUFnSUNBdkx5QnpaV052Ym1SRmJtRmliR1ZrSUQwZ1IyeHZZbUZzVTNSaGRHVThZbTl2YkdWaGJqNG9leUJyWlhrNklDZHpaV052Ym1SZlpXNWhZbXhsWkNjZ2ZTa0tJQ0FnSUdKNWRHVmpJRFlnTHk4Z0luTmxZMjl1WkY5bGJtRmliR1ZrSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qZ3lDaUFnSUNBdkx5QW9kR2hwY3k1elpXTnZibVJGYm1GaWJHVmtMblpoYkhWbElDWW1JRzVtWkU1aGJXVWdQVDA5SUhSb2FYTXVjMlZqYjI1a1RtRnRaUzUyWVd4MVpTQW1KaUJ1Wm1SQmNIQkpaQ0E5UFQwZ2RHaHBjeTV6WldOdmJtUkJjSEF1ZG1Gc2RXVXBDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnWW5vZ2FYTldZV3hwWkU1bVpFRndjRWxrWDJKdmIyeGZabUZzYzJWQU9Bb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3lOZ29nSUNBZ0x5OGdjMlZqYjI1a1RtRnRaU0E5SUVkc2IySmhiRk4wWVhSbFBITjBjbWx1Wno0b2V5QnJaWGs2SUNkelpXTnZibVJmYm1GdFpTY2dmU2tLSUNBZ0lHSjVkR1ZqSURRZ0x5OGdJbk5sWTI5dVpGOXVZVzFsSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qZ3lDaUFnSUNBdkx5QW9kR2hwY3k1elpXTnZibVJGYm1GaWJHVmtMblpoYkhWbElDWW1JRzVtWkU1aGJXVWdQVDA5SUhSb2FYTXVjMlZqYjI1a1RtRnRaUzUyWVd4MVpTQW1KaUJ1Wm1SQmNIQkpaQ0E5UFQwZ2RHaHBjeTV6WldOdmJtUkJjSEF1ZG1Gc2RXVXBDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnWkdsbklESUtJQ0FnSUQwOUNpQWdJQ0JpZWlCcGMxWmhiR2xrVG1aa1FYQndTV1JmWW05dmJGOW1ZV3h6WlVBNENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qSTNDaUFnSUNBdkx5QnpaV052Ym1SQmNIQWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuYzJWamIyNWtYMkZ3Y0NjZ2ZTa0tJQ0FnSUdKNWRHVmpJRFVnTHk4Z0luTmxZMjl1WkY5aGNIQWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02T0RJS0lDQWdJQzh2SUNoMGFHbHpMbk5sWTI5dVpFVnVZV0pzWldRdWRtRnNkV1VnSmlZZ2JtWmtUbUZ0WlNBOVBUMGdkR2hwY3k1elpXTnZibVJPWVcxbExuWmhiSFZsSUNZbUlHNW1aRUZ3Y0Vsa0lEMDlQU0IwYUdsekxuTmxZMjl1WkVGd2NDNTJZV3gxWlNrS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMFgyVjRDaUFnSUNCaGMzTmxjblFnTHk4Z1kyaGxZMnNnUjJ4dlltRnNVM1JoZEdVZ1pYaHBjM1J6Q2lBZ0lDQmthV2NnTVFvZ0lDQWdQVDBLSUNBZ0lHSjZJR2x6Vm1Gc2FXUk9abVJCY0hCSlpGOWliMjlzWDJaaGJITmxRRGdLQ21selZtRnNhV1JPWm1SQmNIQkpaRjlpYjI5c1gzUnlkV1ZBTnpvS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2dwcGMxWmhiR2xrVG1aa1FYQndTV1JmWW05dmJGOXRaWEpuWlVBNU9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPamM1Q2lBZ0lDQXZMeUJwYzFaaGJHbGtUbVprUVhCd1NXUW9ibVprVG1GdFpUb2djM1J5YVc1bkxDQnVabVJCY0hCSlpEb2dkV2x1ZERZMEtUb2dZbTl2YkdWaGJpQjdDaUFnSUNCd2RYTm9ZbmwwWlhNZ01IZ3dNQW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUhWdVkyOTJaWElnTWdvZ0lDQWdjMlYwWW1sMENpQWdJQ0JpZVhSbFl5QTRJQzh2SURCNE1UVXhaamRqTnpVS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnYkc5bkNpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdjbVYwZFhKdUNncHBjMVpoYkdsa1RtWmtRWEJ3U1dSZlltOXZiRjltWVd4elpVQTRPZ29nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdJZ2FYTldZV3hwWkU1bVpFRndjRWxrWDJKdmIyeGZiV1Z5WjJWQU9Rbz0iLCJjbGVhciI6IkkzQnlZV2R0WVNCMlpYSnphVzl1SURFeENpTndjbUZuYldFZ2RIbHdaWFJ5WVdOcklHWmhiSE5sQ2dvdkx5QkFZV3huYjNKaGJtUm1iM1Z1WkdGMGFXOXVMMkZzWjI5eVlXNWtMWFI1Y0dWelkzSnBjSFF2WW1GelpTMWpiMjUwY21GamRDNWtMblJ6T2pwQ1lYTmxRMjl1ZEhKaFkzUXVZMnhsWVhKVGRHRjBaVkJ5YjJkeVlXMG9LU0F0UGlCMWFXNTBOalE2Q20xaGFXNDZDaUFnSUNCd2RYTm9hVzUwSURFS0lDQWdJSEpsZEhWeWJnbz0ifSwiYnl0ZUNvZGUiOnsiYXBwcm92YWwiOiJDeUFFQUFFSTlBTW1DUk50YVdOeWIxOWhiR2R2WDNCbGNsOWpaVzUwQ21acGNuTjBYMjVoYldVSlptbHljM1JmWVhCd0RXWnBjbk4wWDJWdVlXSnNaV1FMYzJWamIyNWtYMjVoYldVS2MyVmpiMjVrWDJGd2NBNXpaV052Ym1SZlpXNWhZbXhsWkF0c1pXRnpkRjlqWlc1MGN3UVZIM3gxTVJrVVJERVlRUUFyZ2dVRUxxdHRKd1NoYUFnQkJIQTdqT2NFNGlPQmdRUkw0aS9HTmhvQWpnVUFMd0JMQUdFQWxRRHdBSUFFVEZ4aHVqWWFBSTRCQUFFQUtZQUFaeW9pWnlzaVp5Y0VnQUJuSndVaVp5Y0dJbWNvSldjbkJ5Vm5JME0yR2dGSkZTUVNSQmMyR2dKSkZTUVNSQmNvVHdKbkp3ZE1aeU5ETmhvQlNSVWtFa1FYSWlobFJBc1dKd2hNVUxBalF5SW5CMlZFSWlobFJFc0JDeklEVHdJV1R3SVdVSUVVRmxCTVVJRWNGbENCZ0szaUJCWlFnZmlPaEFFV1VDY0lURkN3STBNMkdnRkpGU1FTUkJkSk5ob0NTU0paZ1FJSVN3RVZFa1JYQWdCTU5ob0RTUlVrRWtRWFRnSTJHZ1JKRlNNU1JDSlRURUFBRUU4RFNDbFBBbWNxVHdKbksweG5JME5QQXlNU1JDY0VUd0puSndWUEFtY25Ca3huUXYvb05ob0JTU0paZ1FJSVN3RVZFa1JYQWdBMkdnSkpGU1FTUkJjaUsyVkVRUUFVSWlsbFJFc0NFa0VBQ2lJcVpVUkxBUkpBQUI0aUp3WmxSRUVBSlNJbkJHVkVTd0lTUVFBYUlpY0ZaVVJMQVJKQkFBOGpnQUVBSWs4Q1ZDY0lURkN3STBNaVF2L3UiLCJjbGVhciI6IkM0RUJRdz09In0sImNvbXBpbGVySW5mbyI6eyJjb21waWxlciI6InB1eWEiLCJjb21waWxlclZlcnNpb24iOnsibWFqb3IiOjUsIm1pbm9yIjoxMCwicGF0Y2giOjEsImNvbW1pdEhhc2giOm51bGx9fSwiZXZlbnRzIjpbXSwidGVtcGxhdGVWYXJpYWJsZXMiOnt9LCJzY3JhdGNoVmFyaWFibGVzIjp7fX0=";
    }

}

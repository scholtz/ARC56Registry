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

namespace Arc56.Generated.akita_protocol.akita_sc.MockInferenceDAO_4bb18cef
{


    //
    // The Akita DAO state InferenceNetwork reads: AKTA's id, the subscriptions and wallet factory apps, and the inference fees.
    //
    public class MockInferenceDAOProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public MockInferenceDAOProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
            public class AkitaAppList : AVMObjectType
            {
                public ulong Staking { get; set; }

                public ulong Rewards { get; set; }

                public ulong Pool { get; set; }

                public ulong PrizeBox { get; set; }

                public ulong Subscriptions { get; set; }

                public ulong Gate { get; set; }

                public ulong Auction { get; set; }

                public ulong HyperSwap { get; set; }

                public ulong Raffle { get; set; }

                public ulong MetaMerkles { get; set; }

                public ulong Marketplace { get; set; }

                public ulong Wallet { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStaking = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vStaking.From(Staking);
                    ret.AddRange(vStaking.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRewards = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vRewards.From(Rewards);
                    ret.AddRange(vRewards.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vPool = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vPool.From(Pool);
                    ret.AddRange(vPool.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vPrizeBox = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vPrizeBox.From(PrizeBox);
                    ret.AddRange(vPrizeBox.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vSubscriptions = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vSubscriptions.From(Subscriptions);
                    ret.AddRange(vSubscriptions.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vGate = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vGate.From(Gate);
                    ret.AddRange(vGate.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAuction = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vAuction.From(Auction);
                    ret.AddRange(vAuction.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vHyperSwap = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vHyperSwap.From(HyperSwap);
                    ret.AddRange(vHyperSwap.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRaffle = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vRaffle.From(Raffle);
                    ret.AddRange(vRaffle.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMetaMerkles = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vMetaMerkles.From(MetaMerkles);
                    ret.AddRange(vMetaMerkles.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMarketplace = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vMarketplace.From(Marketplace);
                    ret.AddRange(vMarketplace.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vWallet = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vWallet.From(Wallet);
                    ret.AddRange(vWallet.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static AkitaAppList Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new AkitaAppList();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStaking = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vStaking.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStaking = vStaking.ToValue();
                    if (valueStaking is ulong vStakingValue) { ret.Staking = vStakingValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRewards = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vRewards.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueRewards = vRewards.ToValue();
                    if (valueRewards is ulong vRewardsValue) { ret.Rewards = vRewardsValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vPool = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vPool.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valuePool = vPool.ToValue();
                    if (valuePool is ulong vPoolValue) { ret.Pool = vPoolValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vPrizeBox = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vPrizeBox.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valuePrizeBox = vPrizeBox.ToValue();
                    if (valuePrizeBox is ulong vPrizeBoxValue) { ret.PrizeBox = vPrizeBoxValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vSubscriptions = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vSubscriptions.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueSubscriptions = vSubscriptions.ToValue();
                    if (valueSubscriptions is ulong vSubscriptionsValue) { ret.Subscriptions = vSubscriptionsValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vGate = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vGate.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueGate = vGate.ToValue();
                    if (valueGate is ulong vGateValue) { ret.Gate = vGateValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAuction = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAuction.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAuction = vAuction.ToValue();
                    if (valueAuction is ulong vAuctionValue) { ret.Auction = vAuctionValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vHyperSwap = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vHyperSwap.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueHyperSwap = vHyperSwap.ToValue();
                    if (valueHyperSwap is ulong vHyperSwapValue) { ret.HyperSwap = vHyperSwapValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRaffle = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vRaffle.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueRaffle = vRaffle.ToValue();
                    if (valueRaffle is ulong vRaffleValue) { ret.Raffle = vRaffleValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMetaMerkles = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vMetaMerkles.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueMetaMerkles = vMetaMerkles.ToValue();
                    if (valueMetaMerkles is ulong vMetaMerklesValue) { ret.MetaMerkles = vMetaMerklesValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vMarketplace = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vMarketplace.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueMarketplace = vMarketplace.ToValue();
                    if (valueMarketplace is ulong vMarketplaceValue) { ret.Marketplace = vMarketplaceValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vWallet = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vWallet.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueWallet = vWallet.ToValue();
                    if (valueWallet is ulong vWalletValue) { ret.Wallet = vWalletValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as AkitaAppList);
                }
                public bool Equals(AkitaAppList? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(AkitaAppList left, AkitaAppList right)
                {
                    return EqualityComparer<AkitaAppList>.Default.Equals(left, right);
                }
                public static bool operator !=(AkitaAppList left, AkitaAppList right)
                {
                    return !(left == right);
                }

            }

            public class AkitaAssets : AVMObjectType
            {
                public ulong Akta { get; set; }

                public ulong Bones { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAkta = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vAkta.From(Akta);
                    ret.AddRange(vAkta.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vBones = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vBones.From(Bones);
                    ret.AddRange(vBones.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static AkitaAssets Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new AkitaAssets();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAkta = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAkta.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAkta = vAkta.ToValue();
                    if (valueAkta is ulong vAktaValue) { ret.Akta = vAktaValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vBones = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vBones.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueBones = vBones.ToValue();
                    if (valueBones is ulong vBonesValue) { ret.Bones = vBonesValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as AkitaAssets);
                }
                public bool Equals(AkitaAssets? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(AkitaAssets left, AkitaAssets right)
                {
                    return EqualityComparer<AkitaAssets>.Default.Equals(left, right);
                }
                public static bool operator !=(AkitaAssets left, AkitaAssets right)
                {
                    return !(left == right);
                }

            }

            public class InferenceFees : AVMObjectType
            {
                public ulong ChargePercentage { get; set; }

                public ulong ProviderBond { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vChargePercentage = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vChargePercentage.From(ChargePercentage);
                    ret.AddRange(vChargePercentage.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vProviderBond = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vProviderBond.From(ProviderBond);
                    ret.AddRange(vProviderBond.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static InferenceFees Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new InferenceFees();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vChargePercentage = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vChargePercentage.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueChargePercentage = vChargePercentage.ToValue();
                    if (valueChargePercentage is ulong vChargePercentageValue) { ret.ChargePercentage = vChargePercentageValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vProviderBond = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vProviderBond.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueProviderBond = vProviderBond.ToValue();
                    if (valueProviderBond is ulong vProviderBondValue) { ret.ProviderBond = vProviderBondValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as InferenceFees);
                }
                public bool Equals(InferenceFees? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(InferenceFees left, InferenceFees right)
                {
                    return EqualityComparer<InferenceFees>.Default.Equals(left, right);
                }
                public static bool operator !=(InferenceFees left, InferenceFees right)
                {
                    return !(left == right);
                }

            }

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="akta"> </param>
        public async Task Create(ulong akta, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 36, 13, 47, 103 };
            var aktaAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); aktaAbi.From(akta);

            var result = await base.CallApp(new List<object> { abiHandle, aktaAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Create_Transactions(ulong akta, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 36, 13, 47, 103 };
            var aktaAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); aktaAbi.From(akta);

            return await base.MakeTransactionList(new List<object> { abiHandle, aktaAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="chargePercentage"> </param>
        /// <param name="providerBond"> </param>
        public async Task SetInferenceFees(ulong chargePercentage, ulong providerBond, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 78, 208, 155, 143 };
            var chargePercentageAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); chargePercentageAbi.From(chargePercentage);
            var providerBondAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); providerBondAbi.From(providerBond);

            var result = await base.CallApp(new List<object> { abiHandle, chargePercentageAbi, providerBondAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetInferenceFees_Transactions(ulong chargePercentage, ulong providerBond, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 78, 208, 155, 143 };
            var chargePercentageAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); chargePercentageAbi.From(chargePercentage);
            var providerBondAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); providerBondAbi.From(providerBond);

            return await base.MakeTransactionList(new List<object> { abiHandle, chargePercentageAbi, providerBondAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="subscriptions"> </param>
        /// <param name="wallet"> </param>
        public async Task SetApps(ulong subscriptions, ulong wallet, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 196, 175, 193, 23 };
            var subscriptionsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); subscriptionsAbi.From(subscriptions);
            var walletAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); walletAbi.From(wallet);

            var result = await base.CallApp(new List<object> { abiHandle, subscriptionsAbi, walletAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetApps_Transactions(ulong subscriptions, ulong wallet, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 196, 175, 193, 23 };
            var subscriptionsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); subscriptionsAbi.From(subscriptions);
            var walletAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); walletAbi.From(wallet);

            return await base.MakeTransactionList(new List<object> { abiHandle, subscriptionsAbi, walletAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiTW9ja0luZmVyZW5jZURBTyIsImRlc2MiOiJUaGUgQWtpdGEgREFPIHN0YXRlIEluZmVyZW5jZU5ldHdvcmsgcmVhZHM6IEFLVEEncyBpZCwgdGhlIHN1YnNjcmlwdGlvbnMgYW5kIHdhbGxldCBmYWN0b3J5IGFwcHMsIGFuZCB0aGUgaW5mZXJlbmNlIGZlZXMuIiwibmV0d29ya3MiOnt9LCJzdHJ1Y3RzIjp7IkFraXRhQXBwTGlzdCI6W3sibmFtZSI6InN0YWtpbmciLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoicmV3YXJkcyIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJwb29sIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6InByaXplQm94IiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6InN1YnNjcmlwdGlvbnMiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoiZ2F0ZSIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJhdWN0aW9uIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6Imh5cGVyU3dhcCIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJyYWZmbGUiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoibWV0YU1lcmtsZXMiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoibWFya2V0cGxhY2UiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoid2FsbGV0IiwidHlwZSI6InVpbnQ2NCJ9XSwiQWtpdGFBc3NldHMiOlt7Im5hbWUiOiJha3RhIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6ImJvbmVzIiwidHlwZSI6InVpbnQ2NCJ9XSwiSW5mZXJlbmNlRmVlcyI6W3sibmFtZSI6ImNoYXJnZVBlcmNlbnRhZ2UiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoicHJvdmlkZXJCb25kIiwidHlwZSI6InVpbnQ2NCJ9XX0sIk1ldGhvZHMiOlt7Im5hbWUiOiJjcmVhdGUiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiYWt0YSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOlsiTm9PcCJdLCJjYWxsIjpbXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJzZXRJbmZlcmVuY2VGZWVzIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImNoYXJnZVBlcmNlbnRhZ2UiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InByb3ZpZGVyQm9uZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJzZXRBcHBzIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InN1YnNjcmlwdGlvbnMiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6IndhbGxldCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fV0sInN0YXRlIjp7InNjaGVtYSI6eyJnbG9iYWwiOnsiaW50cyI6MCwiYnl0ZXMiOjN9LCJsb2NhbCI6eyJpbnRzIjowLCJieXRlcyI6MH19LCJrZXlzIjp7Imdsb2JhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwia2V5IjoiIn0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwiYm94Ijp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifX0sIm1hcHMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJsb2NhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwicHJlZml4IjpudWxsfSwiYm94Ijp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9fX0sImJhcmVBY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOltdfSwic291cmNlSW5mbyI6eyJhcHByb3ZhbCI6eyJzb3VyY2VJbmZvIjpbeyJwYyI6WzU4LDk0LDEwMywxMzcsMTQ2XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQudWludDY0IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfV0sInBjT2Zmc2V0TWV0aG9kIjoibm9uZSJ9LCJjbGVhciI6eyJzb3VyY2VJbmZvIjpbXSwicGNPZmZzZXRNZXRob2QiOiJub25lIn19LCJzb3VyY2UiOnsiYXBwcm92YWwiOiJJM0J5WVdkdFlTQjJaWEp6YVc5dUlERXhDaU53Y21GbmJXRWdkSGx3WlhSeVlXTnJJR1poYkhObENnb3ZMeUJBWVd4bmIzSmhibVJtYjNWdVpHRjBhVzl1TDJGc1oyOXlZVzVrTFhSNWNHVnpZM0pwY0hRdllYSmpOQzlwYm1SbGVDNWtMblJ6T2pwRGIyNTBjbUZqZEM1aGNIQnliM1poYkZCeWIyZHlZVzBvS1NBdFBpQjFhVzUwTmpRNkNtMWhhVzQ2Q2lBZ0lDQnBiblJqWW14dlkyc2dPQ0F3SURFS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTlwYm1abGNtVnVZMlV2ZEdWemRITXZiVzlqYXkxcGJtWmxjbVZ1WTJVdFpHRnZMbUZzWjI4dWRITTZPUW9nSUNBZ0x5OGdaWGh3YjNKMElHTnNZWE56SUUxdlkydEpibVpsY21WdVkyVkVRVThnWlhoMFpXNWtjeUJEYjI1MGNtRmpkQ0I3Q2lBZ0lDQjBlRzRnVDI1RGIyMXdiR1YwYVc5dUNpQWdJQ0FoQ2lBZ0lDQmhjM05sY25RS0lDQWdJSFI0YmlCQmNIQnNhV05oZEdsdmJrbEVDaUFnSUNCaWVpQnRZV2x1WDJOeVpXRjBaVjlPYjA5d1FEWUtJQ0FnSUhCMWMyaGllWFJsYzNNZ01IZzBaV1F3T1dJNFppQXdlR00wWVdaak1URTNJQzh2SUcxbGRHaHZaQ0FpYzJWMFNXNW1aWEpsYm1ObFJtVmxjeWgxYVc1ME5qUXNkV2x1ZERZMEtYWnZhV1FpTENCdFpYUm9iMlFnSW5ObGRFRndjSE1vZFdsdWREWTBMSFZwYm5RMk5DbDJiMmxrSWdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTUFvZ0lDQWdiV0YwWTJnZ2MyVjBTVzVtWlhKbGJtTmxSbVZsY3lCelpYUkJjSEJ6Q2lBZ0lDQmxjbklLQ20xaGFXNWZZM0psWVhSbFgwNXZUM0JBTmpvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTlwYm1abGNtVnVZMlV2ZEdWemRITXZiVzlqYXkxcGJtWmxjbVZ1WTJVdFpHRnZMbUZzWjI4dWRITTZPUW9nSUNBZ0x5OGdaWGh3YjNKMElHTnNZWE56SUUxdlkydEpibVpsY21WdVkyVkVRVThnWlhoMFpXNWtjeUJEYjI1MGNtRmpkQ0I3Q2lBZ0lDQndkWE5vWW5sMFpYTWdNSGd5TkRCa01tWTJOeUF2THlCdFpYUm9iMlFnSW1OeVpXRjBaU2gxYVc1ME5qUXBkbTlwWkNJS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURBS0lDQWdJRzFoZEdOb0lHTnlaV0YwWlFvZ0lDQWdaWEp5Q2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzFrWVc4dVlXeG5ieTUwY3pvNlRXOWphMGx1Wm1WeVpXNWpaVVJCVHk1amNtVmhkR1ZiY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwamNtVmhkR1U2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFdSaGJ5NWhiR2R2TG5Sek9qRTBDaUFnSUNBdkx5QkFZV0pwYldWMGFHOWtLSHNnYjI1RGNtVmhkR1U2SUNkeVpYRjFhWEpsSnlCOUtRb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1DQXZMeUE0Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5WcGJuUTJOQW9nSUNBZ1luUnZhUW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzFrWVc4dVlXeG5ieTUwY3pveE5nb2dJQ0FnTHk4Z2RHaHBjeTVoYTJsMFlVRnpjMlYwY3k1MllXeDFaU0E5SUhzZ1lXdDBZU3dnWW05dVpYTTZJREFnZlFvZ0lDQWdhWFJ2WWdvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHbDBiMklLSUNBZ0lHTnZibU5oZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxa1lXOHVZV3huYnk1MGN6b3hNQW9nSUNBZ0x5OGdZV3RwZEdGQmMzTmxkSE1nUFNCSGJHOWlZV3hUZEdGMFpUeEJhMmwwWVVGemMyVjBjejRvZXlCclpYazZJRUZyYVhSaFJFRlBSMnh2WW1Gc1UzUmhkR1ZMWlhselFXdHBkR0ZCYzNObGRITWdmU2tLSUNBZ0lIQjFjMmhpZVhSbGN5QWlZV3RwZEdGZllYTnpaWFJ6SWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxa1lXOHVZV3huYnk1MGN6b3hOZ29nSUNBZ0x5OGdkR2hwY3k1aGEybDBZVUZ6YzJWMGN5NTJZV3gxWlNBOUlIc2dZV3QwWVN3Z1ltOXVaWE02SURBZ2ZRb2dJQ0FnYzNkaGNBb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRaR0Z2TG1Gc1oyOHVkSE02TVRjS0lDQWdJQzh2SUhSb2FYTXVjMlYwUVhCd2N5Z3dMQ0F3S1FvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHUjFjQW9nSUNBZ1kyRnNiSE4xWWlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExXUmhieTVoYkdkdkxuUnpPanBOYjJOclNXNW1aWEpsYm1ObFJFRlBMbk5sZEVGd2NITUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRaR0Z2TG1Gc1oyOHVkSE02TVRRS0lDQWdJQzh2SUVCaFltbHRaWFJvYjJRb2V5QnZia055WldGMFpUb2dKM0psY1hWcGNtVW5JSDBwQ2lBZ0lDQnBiblJqWHpJZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzFrWVc4dVlXeG5ieTUwY3pvNlRXOWphMGx1Wm1WeVpXNWpaVVJCVHk1elpYUkpibVpsY21WdVkyVkdaV1Z6VzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS2MyVjBTVzVtWlhKbGJtTmxSbVZsY3pvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTlwYm1abGNtVnVZMlV2ZEdWemRITXZiVzlqYXkxcGJtWmxjbVZ1WTJVdFpHRnZMbUZzWjI4dWRITTZNakFLSUNBZ0lDOHZJSE5sZEVsdVptVnlaVzVqWlVabFpYTW9ZMmhoY21kbFVHVnlZMlZ1ZEdGblpUb2dkV2x1ZERZMExDQndjbTkyYVdSbGNrSnZibVE2SUhWcGJuUTJOQ2s2SUhadmFXUWdld29nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNUW9nSUNBZ1pIVndDaUFnSUNCc1pXNEtJQ0FnSUdsdWRHTmZNQ0F2THlBNENpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1ZG1Gc2FXUWdiblZ0WW1WeUlHOW1JR0o1ZEdWeklHWnZjaUJoY21NMExuVnBiblEyTkFvZ0lDQWdZblJ2YVFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTWdvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTUNBdkx5QTRDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMblZwYm5RMk5Bb2dJQ0FnWW5SdmFRb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJsdVptVnlaVzVqWlM5MFpYTjBjeTl0YjJOckxXbHVabVZ5Wlc1alpTMWtZVzh1WVd4bmJ5NTBjem95TVFvZ0lDQWdMeThnZEdocGN5NXBibVpsY21WdVkyVkdaV1Z6TG5aaGJIVmxJRDBnZXlCamFHRnlaMlZRWlhKalpXNTBZV2RsTENCd2NtOTJhV1JsY2tKdmJtUWdmUW9nSUNBZ2MzZGhjQW9nSUNBZ2FYUnZZZ29nSUNBZ2MzZGhjQW9nSUNBZ2FYUnZZZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFdSaGJ5NWhiR2R2TG5Sek9qRXlDaUFnSUNBdkx5QnBibVpsY21WdVkyVkdaV1Z6SUQwZ1IyeHZZbUZzVTNSaGRHVThTVzVtWlhKbGJtTmxSbVZsY3o0b2V5QnJaWGs2SUVGcmFYUmhSRUZQUjJ4dlltRnNVM1JoZEdWTFpYbHpTVzVtWlhKbGJtTmxSbVZsY3lCOUtRb2dJQ0FnY0hWemFHSjVkR1Z6SUNKcGJtWmxjbVZ1WTJWZlptVmxjeUlLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0WkdGdkxtRnNaMjh1ZEhNNk1qRUtJQ0FnSUM4dklIUm9hWE11YVc1bVpYSmxibU5sUm1WbGN5NTJZV3gxWlNBOUlIc2dZMmhoY21kbFVHVnlZMlZ1ZEdGblpTd2djSEp2ZG1sa1pYSkNiMjVrSUgwS0lDQWdJSE4zWVhBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExXUmhieTVoYkdkdkxuUnpPakl3Q2lBZ0lDQXZMeUJ6WlhSSmJtWmxjbVZ1WTJWR1pXVnpLR05vWVhKblpWQmxjbU5sYm5SaFoyVTZJSFZwYm5RMk5Dd2djSEp2ZG1sa1pYSkNiMjVrT2lCMWFXNTBOalFwT2lCMmIybGtJSHNLSUNBZ0lHbHVkR05mTWlBdkx5QXhDaUFnSUNCeVpYUjFjbTRLQ2dvdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMV1JoYnk1aGJHZHZMblJ6T2pwTmIyTnJTVzVtWlhKbGJtTmxSRUZQTG5ObGRFRndjSE5iY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwelpYUkJjSEJ6T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxa1lXOHVZV3huYnk1MGN6b3lOQW9nSUNBZ0x5OGdjMlYwUVhCd2N5aHpkV0p6WTNKcGNIUnBiMjV6T2lCMWFXNTBOalFzSUhkaGJHeGxkRG9nZFdsdWREWTBLVG9nZG05cFpDQjdDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHdJQzh2SURnS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdWRXbHVkRFkwQ2lBZ0lDQmlkRzlwQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2FXNTBZMTh3SUM4dklEZ0tJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVkV2x1ZERZMENpQWdJQ0JpZEc5cENpQWdJQ0JqWVd4c2MzVmlJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0WkdGdkxtRnNaMjh1ZEhNNk9rMXZZMnRKYm1abGNtVnVZMlZFUVU4dWMyVjBRWEJ3Y3dvZ0lDQWdhVzUwWTE4eUlDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS0NpOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0WkdGdkxtRnNaMjh1ZEhNNk9rMXZZMnRKYm1abGNtVnVZMlZFUVU4dWMyVjBRWEJ3Y3loemRXSnpZM0pwY0hScGIyNXpPaUIxYVc1ME5qUXNJSGRoYkd4bGREb2dkV2x1ZERZMEtTQXRQaUIyYjJsa09ncHpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMV1JoYnk1aGJHZHZMblJ6T2pwTmIyTnJTVzVtWlhKbGJtTmxSRUZQTG5ObGRFRndjSE02Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFdSaGJ5NWhiR2R2TG5Sek9qSTBDaUFnSUNBdkx5QnpaWFJCY0hCektITjFZbk5qY21sd2RHbHZibk02SUhWcGJuUTJOQ3dnZDJGc2JHVjBPaUIxYVc1ME5qUXBPaUIyYjJsa0lIc0tJQ0FnSUhCeWIzUnZJRElnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxa1lXOHVZV3huYnk1MGN6b3lOZ29nSUNBZ0x5OGdjM1JoYTJsdVp6b2dNQ3dnY21WM1lYSmtjem9nTUN3Z2NHOXZiRG9nTUN3Z2NISnBlbVZDYjNnNklEQXNJSE4xWW5OamNtbHdkR2x2Ym5Nc0lHZGhkR1U2SURBc0lHRjFZM1JwYjI0NklEQXNJR2g1Y0dWeVUzZGhjRG9nTUN3S0lDQWdJR2x1ZEdOZk1TQXZMeUF3Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFdSaGJ5NWhiR2R2TG5Sek9qSTFMVEk0Q2lBZ0lDQXZMeUIwYUdsekxtRnJhWFJoUVhCd1RHbHpkQzUyWVd4MVpTQTlJSHNLSUNBZ0lDOHZJQ0FnYzNSaGEybHVaem9nTUN3Z2NtVjNZWEprY3pvZ01Dd2djRzl2YkRvZ01Dd2djSEpwZW1WQ2IzZzZJREFzSUhOMVluTmpjbWx3ZEdsdmJuTXNJR2RoZEdVNklEQXNJR0YxWTNScGIyNDZJREFzSUdoNWNHVnlVM2RoY0RvZ01Dd0tJQ0FnSUM4dklDQWdjbUZtWm14bE9pQXdMQ0J0WlhSaFRXVnlhMnhsY3pvZ01Dd2diV0Z5YTJWMGNHeGhZMlU2SURBc0lIZGhiR3hsZEN3S0lDQWdJQzh2SUgwS0lDQWdJR2wwYjJJS0lDQWdJR1p5WVcxbFgyUnBaeUF0TWdvZ0lDQWdhWFJ2WWdvZ0lDQWdjSFZ6YUdKNWRHVnpJREI0TURBd01EQXdNREF3TURBd01EQXdNREF3TURBd01EQXdNREF3TURBd01EQXdNREF3TURBd01EQXdNREF3TURBd01EQXdNREF3TURBd01EQXdNREF3TUFvZ0lDQWdjM2RoY0FvZ0lDQWdZMjl1WTJGMENpQWdJQ0JrYVdjZ01Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCa2FXY2dNUW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQmthV2NnTVFvZ0lDQWdZMjl1WTJGMENpQWdJQ0JrYVdjZ01Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCa2FXY2dNUW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR1p5WVcxbFgyUnBaeUF0TVFvZ0lDQWdhWFJ2WWdvZ0lDQWdZMjl1WTJGMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExXUmhieTVoYkdkdkxuUnpPakV4Q2lBZ0lDQXZMeUJoYTJsMFlVRndjRXhwYzNRZ1BTQkhiRzlpWVd4VGRHRjBaVHhCYTJsMFlVRndjRXhwYzNRK0tIc2dhMlY1T2lCQmEybDBZVVJCVDBkc2IySmhiRk4wWVhSbFMyVjVjMEZyYVhSaFFYQndUR2x6ZENCOUtRb2dJQ0FnY0hWemFHSjVkR1Z6SUNKaFlXd2lDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMV1JoYnk1aGJHZHZMblJ6T2pJMUxUSTRDaUFnSUNBdkx5QjBhR2x6TG1GcmFYUmhRWEJ3VEdsemRDNTJZV3gxWlNBOUlIc0tJQ0FnSUM4dklDQWdjM1JoYTJsdVp6b2dNQ3dnY21WM1lYSmtjem9nTUN3Z2NHOXZiRG9nTUN3Z2NISnBlbVZDYjNnNklEQXNJSE4xWW5OamNtbHdkR2x2Ym5Nc0lHZGhkR1U2SURBc0lHRjFZM1JwYjI0NklEQXNJR2g1Y0dWeVUzZGhjRG9nTUN3S0lDQWdJQzh2SUNBZ2NtRm1abXhsT2lBd0xDQnRaWFJoVFdWeWEyeGxjem9nTUN3Z2JXRnlhMlYwY0d4aFkyVTZJREFzSUhkaGJHeGxkQ3dLSUNBZ0lDOHZJSDBLSUNBZ0lITjNZWEFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQnlaWFJ6ZFdJSyIsImNsZWFyIjoiSTNCeVlXZHRZU0IyWlhKemFXOXVJREV4Q2lOd2NtRm5iV0VnZEhsd1pYUnlZV05ySUdaaGJITmxDZ292THlCQVlXeG5iM0poYm1SbWIzVnVaR0YwYVc5dUwyRnNaMjl5WVc1a0xYUjVjR1Z6WTNKcGNIUXZZbUZ6WlMxamIyNTBjbUZqZEM1a0xuUnpPanBDWVhObFEyOXVkSEpoWTNRdVkyeGxZWEpUZEdGMFpWQnliMmR5WVcwb0tTQXRQaUIxYVc1ME5qUTZDbTFoYVc0NkNpQWdJQ0J3ZFhOb2FXNTBJREVLSUNBZ0lISmxkSFZ5YmdvPSJ9LCJieXRlQ29kZSI6eyJhcHByb3ZhbCI6IkN5QURDQUFCTVJrVVJERVlRUUFXZ2dJRVR0Q2Jqd1RFcjhFWE5ob0FqZ0lBTXdCZUFJQUVKQTB2WnpZYUFJNEJBQUVBTmhvQlNSVWlFa1FYRmlNV1VJQU1ZV3RwZEdGZllYTnpaWFJ6VEdjalNZZ0FSQ1JETmhvQlNSVWlFa1FYTmhvQ1NSVWlFa1FYVEJaTUZsQ0FEbWx1Wm1WeVpXNWpaVjltWldWelRHY2tRellhQVVrVkloSkVGellhQWtrVkloSkVGNGdBQWlSRGlnSUFJeGFML2hhQUlBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBVEZCTEFWQkxBVkJMQVZCTEFWQkxBVkJNVUl2L0ZsQ0FBMkZoYkV4bmlRPT0iLCJjbGVhciI6IkM0RUJRdz09In0sImNvbXBpbGVySW5mbyI6eyJjb21waWxlciI6InB1eWEiLCJjb21waWxlclZlcnNpb24iOnsibWFqb3IiOjUsIm1pbm9yIjoxMCwicGF0Y2giOjEsImNvbW1pdEhhc2giOm51bGx9fSwiZXZlbnRzIjpbXSwidGVtcGxhdGVWYXJpYWJsZXMiOnt9LCJzY3JhdGNoVmFyaWFibGVzIjp7fX0=";
    }

}

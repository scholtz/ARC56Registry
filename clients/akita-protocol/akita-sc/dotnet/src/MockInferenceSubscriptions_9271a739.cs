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

namespace Arc56.Generated.akita_protocol.akita_sc.MockInferenceSubscriptions_9271a739
{


    //
    // Stands in for Akita's Subscriptions app with the two readonly methods InferenceNetwork calls
    //(`getSubscription`, `isShutdown`), the same ABI. The test writes subscriptions and pays them.
    //
    public class MockInferenceSubscriptionsProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public MockInferenceSubscriptionsProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
            public class ServiceKey : AVMObjectType
            {
                public Algorand.Address Address { get; set; }

                public ulong Id { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAddress = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vAddress.From(Address);
                    ret.AddRange(vAddress.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vId.From(Id);
                    ret.AddRange(vId.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static ServiceKey Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new ServiceKey();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAddress = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vAddress.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAddress = vAddress.ToValue();
                    if (valueAddress is Algorand.Address vAddressValue) { ret.Address = vAddressValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueId = vId.ToValue();
                    if (valueId is ulong vIdValue) { ret.Id = vIdValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as ServiceKey);
                }
                public bool Equals(ServiceKey? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(ServiceKey left, ServiceKey right)
                {
                    return EqualityComparer<ServiceKey>.Default.Equals(left, right);
                }
                public static bool operator !=(ServiceKey left, ServiceKey right)
                {
                    return !(left == right);
                }

            }

            public class SubscriptionInfo : AVMObjectType
            {
                public Algorand.Address Recipient { get; set; }

                public ulong ServiceId { get; set; }

                public ulong StartDate { get; set; }

                public ulong Amount { get; set; }

                public ulong Interval { get; set; }

                public ulong Asset { get; set; }

                public ulong GateId { get; set; }

                public ulong LastPayment { get; set; }

                public ulong Streak { get; set; }

                public ulong Escrowed { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRecipient = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vRecipient.From(Recipient);
                    ret.AddRange(vRecipient.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vServiceId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vServiceId.From(ServiceId);
                    ret.AddRange(vServiceId.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStartDate = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vStartDate.From(StartDate);
                    ret.AddRange(vStartDate.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAmount = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vAmount.From(Amount);
                    ret.AddRange(vAmount.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vInterval = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vInterval.From(Interval);
                    ret.AddRange(vInterval.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAsset = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vAsset.From(Asset);
                    ret.AddRange(vAsset.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vGateId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vGateId.From(GateId);
                    ret.AddRange(vGateId.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vLastPayment = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vLastPayment.From(LastPayment);
                    ret.AddRange(vLastPayment.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStreak = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vStreak.From(Streak);
                    ret.AddRange(vStreak.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vEscrowed = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vEscrowed.From(Escrowed);
                    ret.AddRange(vEscrowed.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static SubscriptionInfo Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new SubscriptionInfo();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRecipient = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vRecipient.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueRecipient = vRecipient.ToValue();
                    if (valueRecipient is Algorand.Address vRecipientValue) { ret.Recipient = vRecipientValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vServiceId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vServiceId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueServiceId = vServiceId.ToValue();
                    if (valueServiceId is ulong vServiceIdValue) { ret.ServiceId = vServiceIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStartDate = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vStartDate.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStartDate = vStartDate.ToValue();
                    if (valueStartDate is ulong vStartDateValue) { ret.StartDate = vStartDateValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAmount = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAmount.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAmount = vAmount.ToValue();
                    if (valueAmount is ulong vAmountValue) { ret.Amount = vAmountValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vInterval = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vInterval.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueInterval = vInterval.ToValue();
                    if (valueInterval is ulong vIntervalValue) { ret.Interval = vIntervalValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAsset = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAsset.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAsset = vAsset.ToValue();
                    if (valueAsset is ulong vAssetValue) { ret.Asset = vAssetValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vGateId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vGateId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueGateId = vGateId.ToValue();
                    if (valueGateId is ulong vGateIdValue) { ret.GateId = vGateIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vLastPayment = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vLastPayment.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueLastPayment = vLastPayment.ToValue();
                    if (valueLastPayment is ulong vLastPaymentValue) { ret.LastPayment = vLastPaymentValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStreak = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vStreak.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStreak = vStreak.ToValue();
                    if (valueStreak is ulong vStreakValue) { ret.Streak = vStreakValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vEscrowed = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vEscrowed.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueEscrowed = vEscrowed.ToValue();
                    if (valueEscrowed is ulong vEscrowedValue) { ret.Escrowed = vEscrowedValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as SubscriptionInfo);
                }
                public bool Equals(SubscriptionInfo? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(SubscriptionInfo left, SubscriptionInfo right)
                {
                    return EqualityComparer<SubscriptionInfo>.Default.Equals(left, right);
                }
                public static bool operator !=(SubscriptionInfo left, SubscriptionInfo right)
                {
                    return !(left == right);
                }

            }

            public class SubscriptionInfoWithExistence : AVMObjectType
            {
                public bool Exists { get; set; }

                public Algorand.Address Recipient { get; set; }

                public ulong ServiceId { get; set; }

                public ulong StartDate { get; set; }

                public ulong Amount { get; set; }

                public ulong Interval { get; set; }

                public ulong Asset { get; set; }

                public ulong GateId { get; set; }

                public ulong LastPayment { get; set; }

                public ulong Streak { get; set; }

                public ulong Escrowed { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vExists = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("bool");
                    vExists.From(Exists);
                    ret.AddRange(vExists.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRecipient = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vRecipient.From(Recipient);
                    ret.AddRange(vRecipient.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vServiceId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vServiceId.From(ServiceId);
                    ret.AddRange(vServiceId.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStartDate = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vStartDate.From(StartDate);
                    ret.AddRange(vStartDate.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAmount = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vAmount.From(Amount);
                    ret.AddRange(vAmount.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vInterval = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vInterval.From(Interval);
                    ret.AddRange(vInterval.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAsset = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vAsset.From(Asset);
                    ret.AddRange(vAsset.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vGateId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vGateId.From(GateId);
                    ret.AddRange(vGateId.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vLastPayment = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vLastPayment.From(LastPayment);
                    ret.AddRange(vLastPayment.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStreak = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vStreak.From(Streak);
                    ret.AddRange(vStreak.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vEscrowed = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vEscrowed.From(Escrowed);
                    ret.AddRange(vEscrowed.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static SubscriptionInfoWithExistence Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new SubscriptionInfoWithExistence();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vExists = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("bool");
                    count = vExists.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueExists = vExists.ToValue();
                    if (valueExists is bool vExistsValue) { ret.Exists = vExistsValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRecipient = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vRecipient.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueRecipient = vRecipient.ToValue();
                    if (valueRecipient is Algorand.Address vRecipientValue) { ret.Recipient = vRecipientValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vServiceId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vServiceId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueServiceId = vServiceId.ToValue();
                    if (valueServiceId is ulong vServiceIdValue) { ret.ServiceId = vServiceIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStartDate = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vStartDate.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStartDate = vStartDate.ToValue();
                    if (valueStartDate is ulong vStartDateValue) { ret.StartDate = vStartDateValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAmount = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAmount.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAmount = vAmount.ToValue();
                    if (valueAmount is ulong vAmountValue) { ret.Amount = vAmountValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vInterval = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vInterval.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueInterval = vInterval.ToValue();
                    if (valueInterval is ulong vIntervalValue) { ret.Interval = vIntervalValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAsset = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAsset.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAsset = vAsset.ToValue();
                    if (valueAsset is ulong vAssetValue) { ret.Asset = vAssetValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vGateId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vGateId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueGateId = vGateId.ToValue();
                    if (valueGateId is ulong vGateIdValue) { ret.GateId = vGateIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vLastPayment = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vLastPayment.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueLastPayment = vLastPayment.ToValue();
                    if (valueLastPayment is ulong vLastPaymentValue) { ret.LastPayment = vLastPaymentValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStreak = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vStreak.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStreak = vStreak.ToValue();
                    if (valueStreak is ulong vStreakValue) { ret.Streak = vStreakValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vEscrowed = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vEscrowed.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueEscrowed = vEscrowed.ToValue();
                    if (valueEscrowed is ulong vEscrowedValue) { ret.Escrowed = vEscrowedValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as SubscriptionInfoWithExistence);
                }
                public bool Equals(SubscriptionInfoWithExistence? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(SubscriptionInfoWithExistence left, SubscriptionInfoWithExistence right)
                {
                    return EqualityComparer<SubscriptionInfoWithExistence>.Default.Equals(left, right);
                }
                public static bool operator !=(SubscriptionInfoWithExistence left, SubscriptionInfoWithExistence right)
                {
                    return !(left == right);
                }

            }

            public class SubscriptionKey : AVMObjectType
            {
                public Algorand.Address Address { get; set; }

                public ulong Id { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAddress = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vAddress.From(Address);
                    ret.AddRange(vAddress.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vId.From(Id);
                    ret.AddRange(vId.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static SubscriptionKey Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new SubscriptionKey();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAddress = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vAddress.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAddress = vAddress.ToValue();
                    if (valueAddress is Algorand.Address vAddressValue) { ret.Address = vAddressValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueId = vId.ToValue();
                    if (valueId is ulong vIdValue) { ret.Id = vIdValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as SubscriptionKey);
                }
                public bool Equals(SubscriptionKey? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(SubscriptionKey left, SubscriptionKey right)
                {
                    return EqualityComparer<SubscriptionKey>.Default.Equals(left, right);
                }
                public static bool operator !=(SubscriptionKey left, SubscriptionKey right)
                {
                    return !(left == right);
                }

            }

        }

        ///<summary>
        ///Writes a subscription that started now, paid now.
        ///</summary>
        /// <param name="key"> SubscriptionKey</param>
        /// <param name="recipient"> </param>
        /// <param name="serviceID"> </param>
        /// <param name="interval"> </param>
        public async Task Subscribe(Structs.SubscriptionKey key, Algorand.Address recipient, ulong serviceID, ulong interval, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 85, 144, 141, 63 };
            var recipientAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); recipientAbi.From(recipient);
            var serviceIDAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); serviceIDAbi.From(serviceID);
            var intervalAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); intervalAbi.From(interval);

            var result = await base.CallApp(new List<object> { abiHandle, key, recipientAbi, serviceIDAbi, intervalAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Subscribe_Transactions(Structs.SubscriptionKey key, Algorand.Address recipient, ulong serviceID, ulong interval, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 85, 144, 141, 63 };
            var recipientAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); recipientAbi.From(recipient);
            var serviceIDAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); serviceIDAbi.From(serviceID);
            var intervalAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); intervalAbi.From(interval);

            return await base.MakeTransactionList(new List<object> { abiHandle, key, recipientAbi, serviceIDAbi, intervalAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Records a payment now.
        ///</summary>
        /// <param name="key"> SubscriptionKey</param>
        public async Task Pay(Structs.SubscriptionKey key, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 162, 251, 242, 255 };

            var result = await base.CallApp(new List<object> { abiHandle, key }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Pay_Transactions(Structs.SubscriptionKey key, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 162, 251, 242, 255 };

            return await base.MakeTransactionList(new List<object> { abiHandle, key }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Sets when the last payment was (to make a subscription lapse).
        ///</summary>
        /// <param name="key"> SubscriptionKey</param>
        /// <param name="lastPayment"> </param>
        public async Task SetLastPayment(Structs.SubscriptionKey key, ulong lastPayment, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 115, 129, 154, 36 };
            var lastPaymentAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); lastPaymentAbi.From(lastPayment);

            var result = await base.CallApp(new List<object> { abiHandle, key, lastPaymentAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetLastPayment_Transactions(Structs.SubscriptionKey key, ulong lastPayment, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 115, 129, 154, 36 };
            var lastPaymentAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); lastPaymentAbi.From(lastPayment);

            return await base.MakeTransactionList(new List<object> { abiHandle, key, lastPaymentAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="address"> </param>
        /// <param name="id"> </param>
        /// <param name="shutdown"> </param>
        public async Task SetShutdown(Algorand.Address address, ulong id, bool shutdown, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 185, 68, 70, 158 };
            var addressAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); addressAbi.From(address);
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); idAbi.From(id);
            var shutdownAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); shutdownAbi.From(shutdown);

            var result = await base.CallApp(new List<object> { abiHandle, addressAbi, idAbi, shutdownAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetShutdown_Transactions(Algorand.Address address, ulong id, bool shutdown, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 185, 68, 70, 158 };
            var addressAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); addressAbi.From(address);
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); idAbi.From(id);
            var shutdownAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); shutdownAbi.From(shutdown);

            return await base.MakeTransactionList(new List<object> { abiHandle, addressAbi, idAbi, shutdownAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="address"> </param>
        /// <param name="id"> </param>
        public async Task<bool> IsShutdown(Algorand.Address address, ulong id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 13, 106, 71, 163 };
            var addressAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); addressAbi.From(address);
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); idAbi.From(id);

            var result = await base.SimApp(new List<object> { abiHandle, addressAbi, idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.Bool();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToBoolean(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> IsShutdown_Transactions(Algorand.Address address, ulong id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 13, 106, 71, 163 };
            var addressAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); addressAbi.From(address);
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); idAbi.From(id);

            return await base.MakeTransactionList(new List<object> { abiHandle, addressAbi, idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="key"> SubscriptionKey</param>
        public async Task<Structs.SubscriptionInfoWithExistence> GetSubscription(Structs.SubscriptionKey key, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 37, 184, 18, 167 };

            var result = await base.SimApp(new List<object> { abiHandle, key }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            return Structs.SubscriptionInfoWithExistence.Parse(lastLogBytes.Skip(4).ToArray());

        }

        public async Task<List<Transaction>> GetSubscription_Transactions(Structs.SubscriptionKey key, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 37, 184, 18, 167 };

            return await base.MakeTransactionList(new List<object> { abiHandle, key }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiTW9ja0luZmVyZW5jZVN1YnNjcmlwdGlvbnMiLCJkZXNjIjoiU3RhbmRzIGluIGZvciBBa2l0YSdzIFN1YnNjcmlwdGlvbnMgYXBwIHdpdGggdGhlIHR3byByZWFkb25seSBtZXRob2RzIEluZmVyZW5jZU5ldHdvcmsgY2FsbHNcbihgZ2V0U3Vic2NyaXB0aW9uYCwgYGlzU2h1dGRvd25gKSwgdGhlIHNhbWUgQUJJLiBUaGUgdGVzdCB3cml0ZXMgc3Vic2NyaXB0aW9ucyBhbmQgcGF5cyB0aGVtLiIsIm5ldHdvcmtzIjp7fSwic3RydWN0cyI6eyJTZXJ2aWNlS2V5IjpbeyJuYW1lIjoiYWRkcmVzcyIsInR5cGUiOiJhZGRyZXNzIn0seyJuYW1lIjoiaWQiLCJ0eXBlIjoidWludDY0In1dLCJTdWJzY3JpcHRpb25JbmZvIjpbeyJuYW1lIjoicmVjaXBpZW50IiwidHlwZSI6ImFkZHJlc3MifSx7Im5hbWUiOiJzZXJ2aWNlSUQiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoic3RhcnREYXRlIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6ImFtb3VudCIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJpbnRlcnZhbCIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJhc3NldCIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJnYXRlSUQiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoibGFzdFBheW1lbnQiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoic3RyZWFrIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6ImVzY3Jvd2VkIiwidHlwZSI6InVpbnQ2NCJ9XSwiU3Vic2NyaXB0aW9uSW5mb1dpdGhFeGlzdGVuY2UiOlt7Im5hbWUiOiJleGlzdHMiLCJ0eXBlIjoiYm9vbCJ9LHsibmFtZSI6InJlY2lwaWVudCIsInR5cGUiOiJhZGRyZXNzIn0seyJuYW1lIjoic2VydmljZUlEIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6InN0YXJ0RGF0ZSIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJhbW91bnQiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoiaW50ZXJ2YWwiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoiYXNzZXQiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoiZ2F0ZUlEIiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6Imxhc3RQYXltZW50IiwidHlwZSI6InVpbnQ2NCJ9LHsibmFtZSI6InN0cmVhayIsInR5cGUiOiJ1aW50NjQifSx7Im5hbWUiOiJlc2Nyb3dlZCIsInR5cGUiOiJ1aW50NjQifV0sIlN1YnNjcmlwdGlvbktleSI6W3sibmFtZSI6ImFkZHJlc3MiLCJ0eXBlIjoiYWRkcmVzcyJ9LHsibmFtZSI6ImlkIiwidHlwZSI6InVpbnQ2NCJ9XX0sIk1ldGhvZHMiOlt7Im5hbWUiOiJzdWJzY3JpYmUiLCJkZXNjIjoiV3JpdGVzIGEgc3Vic2NyaXB0aW9uIHRoYXQgc3RhcnRlZCBub3csIHBhaWQgbm93LiIsImFyZ3MiOlt7InR5cGUiOiIoYWRkcmVzcyx1aW50NjQpIiwic3RydWN0IjoiU3Vic2NyaXB0aW9uS2V5IiwibmFtZSI6ImtleSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJlY2lwaWVudCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoic2VydmljZUlEIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpbnRlcnZhbCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJwYXkiLCJkZXNjIjoiUmVjb3JkcyBhIHBheW1lbnQgbm93LiIsImFyZ3MiOlt7InR5cGUiOiIoYWRkcmVzcyx1aW50NjQpIiwic3RydWN0IjoiU3Vic2NyaXB0aW9uS2V5IiwibmFtZSI6ImtleSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJzZXRMYXN0UGF5bWVudCIsImRlc2MiOiJTZXRzIHdoZW4gdGhlIGxhc3QgcGF5bWVudCB3YXMgKHRvIG1ha2UgYSBzdWJzY3JpcHRpb24gbGFwc2UpLiIsImFyZ3MiOlt7InR5cGUiOiIoYWRkcmVzcyx1aW50NjQpIiwic3RydWN0IjoiU3Vic2NyaXB0aW9uS2V5IiwibmFtZSI6ImtleSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoibGFzdFBheW1lbnQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic2V0U2h1dGRvd24iLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImFkZHJlc3MiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImlkIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJib29sIiwic3RydWN0IjpudWxsLCJuYW1lIjoic2h1dGRvd24iLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiaXNTaHV0ZG93biIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiYWRkcmVzcyIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoiYm9vbCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6dHJ1ZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJnZXRTdWJzY3JpcHRpb24iLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiKGFkZHJlc3MsdWludDY0KSIsInN0cnVjdCI6IlN1YnNjcmlwdGlvbktleSIsIm5hbWUiOiJrZXkiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoiKGJvb2wsYWRkcmVzcyx1aW50NjQsdWludDY0LHVpbnQ2NCx1aW50NjQsdWludDY0LHVpbnQ2NCx1aW50NjQsdWludDY0LHVpbnQ2NCkiLCJzdHJ1Y3QiOiJTdWJzY3JpcHRpb25JbmZvV2l0aEV4aXN0ZW5jZSIsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOnRydWUsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX1dLCJzdGF0ZSI6eyJzY2hlbWEiOnsiZ2xvYmFsIjp7ImludHMiOjAsImJ5dGVzIjowfSwibG9jYWwiOnsiaW50cyI6MCwiYnl0ZXMiOjB9fSwia2V5cyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJsb2NhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwia2V5IjoiIn0sImJveCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwia2V5IjoiIn19LCJtYXBzIjp7Imdsb2JhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwicHJlZml4IjpudWxsfSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImJveCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwicHJlZml4IjpudWxsfX19LCJiYXJlQWN0aW9ucyI6eyJjcmVhdGUiOlsiTm9PcCJdLCJjYWxsIjpbXX0sInNvdXJjZUluZm8iOnsiYXBwcm92YWwiOnsic291cmNlSW5mbyI6W3sicGMiOls0NzJdLCJlcnJvck1lc3NhZ2UiOiJCb3ggbXVzdCBoYXZlIHZhbHVlIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTk1LDIwOCwyMzVdLCJlcnJvck1lc3NhZ2UiOiJpbmRleCBvdXQgb2YgYm91bmRzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjY0XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQuYm9vbCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzEwNCwyNDcsMzA4XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQuc3RhdGljX2FycmF5PGFyYzQudWludDgsIDMyPiIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzExMiwxMjEsMjI2LDI1NSwzMTZdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC51aW50NjQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls5NSwxODAsMjE4LDM0Nl0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBzbWFydF9jb250cmFjdHMvc3Vic2NyaXB0aW9ucy90eXBlcy50czo6U3Vic2NyaXB0aW9uS2V5IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfV0sInBjT2Zmc2V0TWV0aG9kIjoibm9uZSJ9LCJjbGVhciI6eyJzb3VyY2VJbmZvIjpbXSwicGNPZmZzZXRNZXRob2QiOiJub25lIn19LCJzb3VyY2UiOnsiYXBwcm92YWwiOiJJM0J5WVdkdFlTQjJaWEp6YVc5dUlERXhDaU53Y21GbmJXRWdkSGx3WlhSeVlXTnJJR1poYkhObENnb3ZMeUJBWVd4bmIzSmhibVJtYjNWdVpHRjBhVzl1TDJGc1oyOXlZVzVrTFhSNWNHVnpZM0pwY0hRdllYSmpOQzlwYm1SbGVDNWtMblJ6T2pwRGIyNTBjbUZqZEM1aGNIQnliM1poYkZCeWIyZHlZVzBvS1NBdFBpQjFhVzUwTmpRNkNtMWhhVzQ2Q2lBZ0lDQnBiblJqWW14dlkyc2dNU0E0SURRd0lEQUtJQ0FnSUdKNWRHVmpZbXh2WTJzZ0luTWlJQ0o0SWlBd2VERTFNV1kzWXpjMUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem94TVFvZ0lDQWdMeThnWlhod2IzSjBJR05zWVhOeklFMXZZMnRKYm1abGNtVnVZMlZUZFdKelkzSnBjSFJwYjI1eklHVjRkR1Z1WkhNZ1EyOXVkSEpoWTNRZ2V3b2dJQ0FnZEhodUlFNTFiVUZ3Y0VGeVozTUtJQ0FnSUdKNklHMWhhVzVmWDE5aGJHZHZkSE5mWHk1a1pXWmhkV3gwUTNKbFlYUmxRREV6Q2lBZ0lDQjBlRzRnVDI1RGIyMXdiR1YwYVc5dUNpQWdJQ0FoQ2lBZ0lDQmhjM05sY25RS0lDQWdJSFI0YmlCQmNIQnNhV05oZEdsdmJrbEVDaUFnSUNCaGMzTmxjblFLSUNBZ0lIQjFjMmhpZVhSbGMzTWdNSGcxTlRrd09HUXpaaUF3ZUdFeVptSm1NbVptSURCNE56TTRNVGxoTWpRZ01IaGlPVFEwTkRZNVpTQXdlREJrTm1FME4yRXpJREI0TWpWaU9ERXlZVGNnTHk4Z2JXVjBhRzlrSUNKemRXSnpZM0pwWW1Vb0tHRmtaSEpsYzNNc2RXbHVkRFkwS1N4aFpHUnlaWE56TEhWcGJuUTJOQ3gxYVc1ME5qUXBkbTlwWkNJc0lHMWxkR2h2WkNBaWNHRjVLQ2hoWkdSeVpYTnpMSFZwYm5RMk5Da3BkbTlwWkNJc0lHMWxkR2h2WkNBaWMyVjBUR0Z6ZEZCaGVXMWxiblFvS0dGa1pISmxjM01zZFdsdWREWTBLU3gxYVc1ME5qUXBkbTlwWkNJc0lHMWxkR2h2WkNBaWMyVjBVMmgxZEdSdmQyNG9ZV1JrY21WemN5eDFhVzUwTmpRc1ltOXZiQ2wyYjJsa0lpd2diV1YwYUc5a0lDSnBjMU5vZFhSa2IzZHVLR0ZrWkhKbGMzTXNkV2x1ZERZMEtXSnZiMndpTENCdFpYUm9iMlFnSW1kbGRGTjFZbk5qY21sd2RHbHZiaWdvWVdSa2NtVnpjeXgxYVc1ME5qUXBLU2hpYjI5c0xHRmtaSEpsYzNNc2RXbHVkRFkwTEhWcGJuUTJOQ3gxYVc1ME5qUXNkV2x1ZERZMExIVnBiblEyTkN4MWFXNTBOalFzZFdsdWREWTBMSFZwYm5RMk5DeDFhVzUwTmpRcElnb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Bb2dJQ0FnYldGMFkyZ2djM1ZpYzJOeWFXSmxJSEJoZVNCelpYUk1ZWE4wVUdGNWJXVnVkQ0J6WlhSVGFIVjBaRzkzYmlCcGMxTm9kWFJrYjNkdUlHZGxkRk4xWW5OamNtbHdkR2x2YmdvZ0lDQWdaWEp5Q2dwdFlXbHVYMTlmWVd4bmIzUnpYMTh1WkdWbVlYVnNkRU55WldGMFpVQXhNem9LSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0YzNWaWMyTnlhWEIwYVc5dWN5NWhiR2R2TG5Sek9qRXhDaUFnSUNBdkx5QmxlSEJ2Y25RZ1kyeGhjM01nVFc5amEwbHVabVZ5Wlc1alpWTjFZbk5qY21sd2RHbHZibk1nWlhoMFpXNWtjeUJEYjI1MGNtRmpkQ0I3Q2lBZ0lDQjBlRzRnVDI1RGIyMXdiR1YwYVc5dUNpQWdJQ0FoQ2lBZ0lDQjBlRzRnUVhCd2JHbGpZWFJwYjI1SlJBb2dJQ0FnSVFvZ0lDQWdKaVlLSUNBZ0lISmxkSFZ5YmdvS0NpOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0YzNWaWMyTnlhWEIwYVc5dWN5NWhiR2R2TG5Sek9qcE5iMk5yU1c1bVpYSmxibU5sVTNWaWMyTnlhWEIwYVc5dWN5NXpkV0p6WTNKcFltVmJjbTkxZEdsdVoxMG9LU0F0UGlCMmIybGtPZ3B6ZFdKelkzSnBZbVU2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFhOMVluTmpjbWx3ZEdsdmJuTXVZV3huYnk1MGN6b3hOZ29nSUNBZ0x5OGdjM1ZpYzJOeWFXSmxLR3RsZVRvZ1UzVmljMk55YVhCMGFXOXVTMlY1TENCeVpXTnBjR2xsYm5RNklFRmpZMjkxYm5Rc0lITmxjblpwWTJWSlJEb2dVMlZ5ZG1salpVbEVMQ0JwYm5SbGNuWmhiRG9nZFdsdWREWTBLVG9nZG05cFpDQjdDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHlJQzh2SURRd0NpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1ZG1Gc2FXUWdiblZ0WW1WeUlHOW1JR0o1ZEdWeklHWnZjaUJ6YldGeWRGOWpiMjUwY21GamRITXZjM1ZpYzJOeWFYQjBhVzl1Y3k5MGVYQmxjeTUwY3pvNlUzVmljMk55YVhCMGFXOXVTMlY1Q2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2NIVnphR2x1ZENBek1nb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNXpkR0YwYVdOZllYSnlZWGs4WVhKak5DNTFhVzUwT0N3Z016SStDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXpDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHhJQzh2SURnS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdWRXbHVkRFkwQ2lBZ0lDQmlkRzlwQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUEwQ2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2FXNTBZMTh4SUM4dklEZ0tJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVkV2x1ZERZMENpQWdJQ0JpZEc5cENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem94T0FvZ0lDQWdMeThnY21WamFYQnBaVzUwTENCelpYSjJhV05sU1VRc0lITjBZWEowUkdGMFpUb2dSMnh2WW1Gc0xteGhkR1Z6ZEZScGJXVnpkR0Z0Y0N3Z1lXMXZkVzUwT2lBeExDQnBiblJsY25aaGJDd2dZWE56WlhRNklEQXNJR2RoZEdWSlJEb2dNQ3dLSUNBZ0lHZHNiMkpoYkNCTVlYUmxjM1JVYVcxbGMzUmhiWEFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0YzNWaWMyTnlhWEIwYVc5dWN5NWhiR2R2TG5Sek9qRTVDaUFnSUNBdkx5QnNZWE4wVUdGNWJXVnVkRG9nUjJ4dlltRnNMbXhoZEdWemRGUnBiV1Z6ZEdGdGNDd2djM1J5WldGck9pQXhMQ0JsYzJOeWIzZGxaRG9nTUN3S0lDQWdJR1IxY0FvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxemRXSnpZM0pwY0hScGIyNXpMbUZzWjI4dWRITTZNVGN0TWpBS0lDQWdJQzh2SUhSb2FYTXVjM1ZpYzJOeWFYQjBhVzl1Y3loclpYa3BMblpoYkhWbElEMGdld29nSUNBZ0x5OGdJQ0J5WldOcGNHbGxiblFzSUhObGNuWnBZMlZKUkN3Z2MzUmhjblJFWVhSbE9pQkhiRzlpWVd3dWJHRjBaWE4wVkdsdFpYTjBZVzF3TENCaGJXOTFiblE2SURFc0lHbHVkR1Z5ZG1Gc0xDQmhjM05sZERvZ01Dd2daMkYwWlVsRU9pQXdMQW9nSUNBZ0x5OGdJQ0JzWVhOMFVHRjViV1Z1ZERvZ1IyeHZZbUZzTG14aGRHVnpkRlJwYldWemRHRnRjQ3dnYzNSeVpXRnJPaUF4TENCbGMyTnliM2RsWkRvZ01Dd0tJQ0FnSUM4dklIMEtJQ0FnSUhWdVkyOTJaWElnTXdvZ0lDQWdhWFJ2WWdvZ0lDQWdkVzVqYjNabGNpQTBDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnYVhSdllnb2dJQ0FnWTI5dVkyRjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pveE9Bb2dJQ0FnTHk4Z2NtVmphWEJwWlc1MExDQnpaWEoyYVdObFNVUXNJSE4wWVhKMFJHRjBaVG9nUjJ4dlltRnNMbXhoZEdWemRGUnBiV1Z6ZEdGdGNDd2dZVzF2ZFc1ME9pQXhMQ0JwYm5SbGNuWmhiQ3dnWVhOelpYUTZJREFzSUdkaGRHVkpSRG9nTUN3S0lDQWdJR2x1ZEdOZk1DQXZMeUF4Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFhOMVluTmpjbWx3ZEdsdmJuTXVZV3huYnk1MGN6b3hOeTB5TUFvZ0lDQWdMeThnZEdocGN5NXpkV0p6WTNKcGNIUnBiMjV6S0d0bGVTa3VkbUZzZFdVZ1BTQjdDaUFnSUNBdkx5QWdJSEpsWTJsd2FXVnVkQ3dnYzJWeWRtbGpaVWxFTENCemRHRnlkRVJoZEdVNklFZHNiMkpoYkM1c1lYUmxjM1JVYVcxbGMzUmhiWEFzSUdGdGIzVnVkRG9nTVN3Z2FXNTBaWEoyWVd3c0lHRnpjMlYwT2lBd0xDQm5ZWFJsU1VRNklEQXNDaUFnSUNBdkx5QWdJR3hoYzNSUVlYbHRaVzUwT2lCSGJHOWlZV3d1YkdGMFpYTjBWR2x0WlhOMFlXMXdMQ0J6ZEhKbFlXczZJREVzSUdWelkzSnZkMlZrT2lBd0xBb2dJQ0FnTHk4Z2ZRb2dJQ0FnYVhSdllnb2dJQ0FnYzNkaGNBb2dJQ0FnWkdsbklERUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ2RXNWpiM1psY2lBekNpQWdJQ0JwZEc5aUNpQWdJQ0JqYjI1allYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pFNENpQWdJQ0F2THlCeVpXTnBjR2xsYm5Rc0lITmxjblpwWTJWSlJDd2djM1JoY25SRVlYUmxPaUJIYkc5aVlXd3ViR0YwWlhOMFZHbHRaWE4wWVcxd0xDQmhiVzkxYm5RNklERXNJR2x1ZEdWeWRtRnNMQ0JoYzNObGREb2dNQ3dnWjJGMFpVbEVPaUF3TEFvZ0lDQWdhVzUwWTE4eklDOHZJREFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0YzNWaWMyTnlhWEIwYVc5dWN5NWhiR2R2TG5Sek9qRTNMVEl3Q2lBZ0lDQXZMeUIwYUdsekxuTjFZbk5qY21sd2RHbHZibk1vYTJWNUtTNTJZV3gxWlNBOUlIc0tJQ0FnSUM4dklDQWdjbVZqYVhCcFpXNTBMQ0J6WlhKMmFXTmxTVVFzSUhOMFlYSjBSR0YwWlRvZ1IyeHZZbUZzTG14aGRHVnpkRlJwYldWemRHRnRjQ3dnWVcxdmRXNTBPaUF4TENCcGJuUmxjblpoYkN3Z1lYTnpaWFE2SURBc0lHZGhkR1ZKUkRvZ01Dd0tJQ0FnSUM4dklDQWdiR0Z6ZEZCaGVXMWxiblE2SUVkc2IySmhiQzVzWVhSbGMzUlVhVzFsYzNSaGJYQXNJSE4wY21WaGF6b2dNU3dnWlhOamNtOTNaV1E2SURBc0NpQWdJQ0F2THlCOUNpQWdJQ0JwZEc5aUNpQWdJQ0J6ZDJGd0NpQWdJQ0JrYVdjZ01Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCa2FXY2dNUW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQjFibU52ZG1WeUlETUtJQ0FnSUdsMGIySUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JqYjI1allYUUtJQ0FnSUhOM1lYQUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzF6ZFdKelkzSnBjSFJwYjI1ekxtRnNaMjh1ZEhNNk1USUtJQ0FnSUM4dklITjFZbk5qY21sd2RHbHZibk1nUFNCQ2IzaE5ZWEE4VTNWaWMyTnlhWEIwYVc5dVMyVjVMQ0JUZFdKelkzSnBjSFJwYjI1SmJtWnZQaWg3SUd0bGVWQnlaV1pwZURvZ0ozTW5JSDBwQ2lBZ0lDQmllWFJsWTE4d0lDOHZJQ0p6SWdvZ0lDQWdkVzVqYjNabGNpQXlDaUFnSUNCamIyNWpZWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0YzNWaWMyTnlhWEIwYVc5dWN5NWhiR2R2TG5Sek9qRTNMVEl3Q2lBZ0lDQXZMeUIwYUdsekxuTjFZbk5qY21sd2RHbHZibk1vYTJWNUtTNTJZV3gxWlNBOUlIc0tJQ0FnSUM4dklDQWdjbVZqYVhCcFpXNTBMQ0J6WlhKMmFXTmxTVVFzSUhOMFlYSjBSR0YwWlRvZ1IyeHZZbUZzTG14aGRHVnpkRlJwYldWemRHRnRjQ3dnWVcxdmRXNTBPaUF4TENCcGJuUmxjblpoYkN3Z1lYTnpaWFE2SURBc0lHZGhkR1ZKUkRvZ01Dd0tJQ0FnSUM4dklDQWdiR0Z6ZEZCaGVXMWxiblE2SUVkc2IySmhiQzVzWVhSbGMzUlVhVzFsYzNSaGJYQXNJSE4wY21WaGF6b2dNU3dnWlhOamNtOTNaV1E2SURBc0NpQWdJQ0F2THlCOUNpQWdJQ0J6ZDJGd0NpQWdJQ0JpYjNoZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pveE5nb2dJQ0FnTHk4Z2MzVmljMk55YVdKbEtHdGxlVG9nVTNWaWMyTnlhWEIwYVc5dVMyVjVMQ0J5WldOcGNHbGxiblE2SUVGalkyOTFiblFzSUhObGNuWnBZMlZKUkRvZ1UyVnlkbWxqWlVsRUxDQnBiblJsY25aaGJEb2dkV2x1ZERZMEtUb2dkbTlwWkNCN0NpQWdJQ0JwYm5Salh6QWdMeThnTVFvZ0lDQWdjbVYwZFhKdUNnb0tMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxemRXSnpZM0pwY0hScGIyNXpMbUZzWjI4dWRITTZPazF2WTJ0SmJtWmxjbVZ1WTJWVGRXSnpZM0pwY0hScGIyNXpMbkJoZVZ0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNuQmhlVG9LSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0YzNWaWMyTnlhWEIwYVc5dWN5NWhiR2R2TG5Sek9qSTBDaUFnSUNBdkx5QndZWGtvYTJWNU9pQlRkV0p6WTNKcGNIUnBiMjVMWlhrcE9pQjJiMmxrSUhzS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURFS0lDQWdJR1IxY0FvZ0lDQWdiR1Z1Q2lBZ0lDQnBiblJqWHpJZ0x5OGdOREFLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlITnRZWEowWDJOdmJuUnlZV04wY3k5emRXSnpZM0pwY0hScGIyNXpMM1I1Y0dWekxuUnpPanBUZFdKelkzSnBjSFJwYjI1TFpYa0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pJMUNpQWdJQ0F2THlCMGFHbHpMbk4xWW5OamNtbHdkR2x2Ym5Nb2EyVjVLUzUyWVd4MVpTNXNZWE4wVUdGNWJXVnVkQ0E5SUVkc2IySmhiQzVzWVhSbGMzUlVhVzFsYzNSaGJYQUtJQ0FnSUdkc2IySmhiQ0JNWVhSbGMzUlVhVzFsYzNSaGJYQUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pFeUNpQWdJQ0F2THlCemRXSnpZM0pwY0hScGIyNXpJRDBnUW05NFRXRndQRk4xWW5OamNtbHdkR2x2Ymt0bGVTd2dVM1ZpYzJOeWFYQjBhVzl1U1c1bWJ6NG9leUJyWlhsUWNtVm1hWGc2SUNkekp5QjlLUW9nSUNBZ1lubDBaV05mTUNBdkx5QWljeUlLSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnWTI5dVkyRjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pveU5Rb2dJQ0FnTHk4Z2RHaHBjeTV6ZFdKelkzSnBjSFJwYjI1ektHdGxlU2t1ZG1Gc2RXVXViR0Z6ZEZCaGVXMWxiblFnUFNCSGJHOWlZV3d1YkdGMFpYTjBWR2x0WlhOMFlXMXdDaUFnSUNCemQyRndDaUFnSUNCcGRHOWlDaUFnSUNCa2FXY2dNUW9nSUNBZ2NIVnphR2x1ZENBNE1Bb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmliM2hmY21Wd2JHRmpaU0F2THlCdmJpQmxjbkp2Y2pvZ2FXNWtaWGdnYjNWMElHOW1JR0p2ZFc1a2N3b2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJsdVptVnlaVzVqWlM5MFpYTjBjeTl0YjJOckxXbHVabVZ5Wlc1alpTMXpkV0p6WTNKcGNIUnBiMjV6TG1Gc1oyOHVkSE02TWpZS0lDQWdJQzh2SUhSb2FYTXVjM1ZpYzJOeWFYQjBhVzl1Y3loclpYa3BMblpoYkhWbExuTjBjbVZoYXlBOUlIUm9hWE11YzNWaWMyTnlhWEIwYVc5dWN5aHJaWGtwTG5aaGJIVmxMbk4wY21WaGF5QXJJREVLSUNBZ0lHUjFjQW9nSUNBZ1ltOTRYMmRsZEFvZ0lDQWdjRzl3Q2lBZ0lDQndkWE5vYVc1MElEZzRDaUFnSUNCbGVIUnlZV04wWDNWcGJuUTJOQW9nSUNBZ2FXNTBZMTh3SUM4dklERUtJQ0FnSUNzS0lDQWdJR2wwYjJJS0lDQWdJSEIxYzJocGJuUWdPRGdLSUNBZ0lITjNZWEFLSUNBZ0lHSnZlRjl5WlhCc1lXTmxJQzh2SUc5dUlHVnljbTl5T2lCcGJtUmxlQ0J2ZFhRZ2IyWWdZbTkxYm1SekNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem95TkFvZ0lDQWdMeThnY0dGNUtHdGxlVG9nVTNWaWMyTnlhWEIwYVc5dVMyVjVLVG9nZG05cFpDQjdDaUFnSUNCcGJuUmpYekFnTHk4Z01Rb2dJQ0FnY21WMGRYSnVDZ29LTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJsdVptVnlaVzVqWlM5MFpYTjBjeTl0YjJOckxXbHVabVZ5Wlc1alpTMXpkV0p6WTNKcGNIUnBiMjV6TG1Gc1oyOHVkSE02T2sxdlkydEpibVpsY21WdVkyVlRkV0p6WTNKcGNIUnBiMjV6TG5ObGRFeGhjM1JRWVhsdFpXNTBXM0p2ZFhScGJtZGRLQ2tnTFQ0Z2RtOXBaRG9LYzJWMFRHRnpkRkJoZVcxbGJuUTZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pvek1Bb2dJQ0FnTHk4Z2MyVjBUR0Z6ZEZCaGVXMWxiblFvYTJWNU9pQlRkV0p6WTNKcGNIUnBiMjVMWlhrc0lHeGhjM1JRWVhsdFpXNTBPaUIxYVc1ME5qUXBPaUIyYjJsa0lIc0tJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklERUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6SWdMeThnTkRBS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXpkV0p6WTNKcGNIUnBiMjV6TDNSNWNHVnpMblJ6T2pwVGRXSnpZM0pwY0hScGIyNUxaWGtLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJRElLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCcGJuUmpYekVnTHk4Z09Bb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNTFhVzUwTmpRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTlwYm1abGNtVnVZMlV2ZEdWemRITXZiVzlqYXkxcGJtWmxjbVZ1WTJVdGMzVmljMk55YVhCMGFXOXVjeTVoYkdkdkxuUnpPakV5Q2lBZ0lDQXZMeUJ6ZFdKelkzSnBjSFJwYjI1eklEMGdRbTk0VFdGd1BGTjFZbk5qY21sd2RHbHZia3RsZVN3Z1UzVmljMk55YVhCMGFXOXVTVzVtYno0b2V5QnJaWGxRY21WbWFYZzZJQ2R6SnlCOUtRb2dJQ0FnWW5sMFpXTmZNQ0F2THlBaWN5SUtJQ0FnSUhWdVkyOTJaWElnTWdvZ0lDQWdZMjl1WTJGMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem96TVFvZ0lDQWdMeThnZEdocGN5NXpkV0p6WTNKcGNIUnBiMjV6S0d0bGVTa3VkbUZzZFdVdWJHRnpkRkJoZVcxbGJuUWdQU0JzWVhOMFVHRjViV1Z1ZEFvZ0lDQWdjSFZ6YUdsdWRDQTRNQW9nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JpYjNoZmNtVndiR0ZqWlNBdkx5QnZiaUJsY25KdmNqb2dhVzVrWlhnZ2IzVjBJRzltSUdKdmRXNWtjd29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzF6ZFdKelkzSnBjSFJwYjI1ekxtRnNaMjh1ZEhNNk16QUtJQ0FnSUM4dklITmxkRXhoYzNSUVlYbHRaVzUwS0d0bGVUb2dVM1ZpYzJOeWFYQjBhVzl1UzJWNUxDQnNZWE4wVUdGNWJXVnVkRG9nZFdsdWREWTBLVG9nZG05cFpDQjdDaUFnSUNCcGJuUmpYekFnTHk4Z01Rb2dJQ0FnY21WMGRYSnVDZ29LTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJsdVptVnlaVzVqWlM5MFpYTjBjeTl0YjJOckxXbHVabVZ5Wlc1alpTMXpkV0p6WTNKcGNIUnBiMjV6TG1Gc1oyOHVkSE02T2sxdlkydEpibVpsY21WdVkyVlRkV0p6WTNKcGNIUnBiMjV6TG5ObGRGTm9kWFJrYjNkdVczSnZkWFJwYm1kZEtDa2dMVDRnZG05cFpEb0tjMlYwVTJoMWRHUnZkMjQ2Q2lBZ0lDQnBiblJqWHpNZ0x5OGdNQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzF6ZFdKelkzSnBjSFJwYjI1ekxtRnNaMjh1ZEhNNk16UUtJQ0FnSUM4dklITmxkRk5vZFhSa2IzZHVLR0ZrWkhKbGMzTTZJRUZqWTI5MWJuUXNJR2xrT2lCMWFXNTBOalFzSUhOb2RYUmtiM2R1T2lCaWIyOXNaV0Z1S1RvZ2RtOXBaQ0I3Q2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF4Q2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2NIVnphR2x1ZENBek1nb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNXpkR0YwYVdOZllYSnlZWGs4WVhKak5DNTFhVzUwT0N3Z016SStDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXlDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHhJQzh2SURnS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdWRXbHVkRFkwQ2lBZ0lDQmlkRzlwQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF6Q2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2FXNTBZMTh3SUM4dklERUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVZbTl2YkFvZ0lDQWdhVzUwWTE4eklDOHZJREFLSUNBZ0lHZGxkR0pwZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxemRXSnpZM0pwY0hScGIyNXpMbUZzWjI4dWRITTZNelVLSUNBZ0lDOHZJR2xtSUNoemFIVjBaRzkzYmlrZ2RHaHBjeTV6YUhWMFpHOTNibk1vZXlCaFpHUnlaWE56TENCcFpDQjlLUzUyWVd4MVpTQTlJREVLSUNBZ0lHSjZJSE5sZEZOb2RYUmtiM2R1WDJWc2MyVmZZbTlrZVVBekNpQWdJQ0JwZEc5aUNpQWdJQ0JqYjI1allYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pFekNpQWdJQ0F2THlCemFIVjBaRzkzYm5NZ1BTQkNiM2hOWVhBOFUyVnlkbWxqWlV0bGVTd2dkV2x1ZERZMFBpaDdJR3RsZVZCeVpXWnBlRG9nSjNnbklIMHBDaUFnSUNCaWVYUmxZMTh4SUM4dklDSjRJZ29nSUNBZ2MzZGhjQW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFhOMVluTmpjbWx3ZEdsdmJuTXVZV3huYnk1MGN6b3pOUW9nSUNBZ0x5OGdhV1lnS0hOb2RYUmtiM2R1S1NCMGFHbHpMbk5vZFhSa2IzZHVjeWg3SUdGa1pISmxjM01zSUdsa0lIMHBMblpoYkhWbElEMGdNUW9nSUNBZ2FXNTBZMTh3SUM4dklERUtJQ0FnSUdsMGIySUtJQ0FnSUdKdmVGOXdkWFFLQ25ObGRGTm9kWFJrYjNkdVgyRm1kR1Z5WDJsbVgyVnNjMlZBTmpvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTlwYm1abGNtVnVZMlV2ZEdWemRITXZiVzlqYXkxcGJtWmxjbVZ1WTJVdGMzVmljMk55YVhCMGFXOXVjeTVoYkdkdkxuUnpPak0wQ2lBZ0lDQXZMeUJ6WlhSVGFIVjBaRzkzYmloaFpHUnlaWE56T2lCQlkyTnZkVzUwTENCcFpEb2dkV2x1ZERZMExDQnphSFYwWkc5M2Jqb2dZbTl2YkdWaGJpazZJSFp2YVdRZ2V3b2dJQ0FnYVc1MFkxOHdJQzh2SURFS0lDQWdJSEpsZEhWeWJnb0tjMlYwVTJoMWRHUnZkMjVmWld4elpWOWliMlI1UURNNkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem96TmdvZ0lDQWdMeThnWld4elpTQnBaaUFvZEdocGN5NXphSFYwWkc5M2JuTW9leUJoWkdSeVpYTnpMQ0JwWkNCOUtTNWxlR2x6ZEhNcElIUm9hWE11YzJoMWRHUnZkMjV6S0hzZ1lXUmtjbVZ6Y3l3Z2FXUWdmU2t1WkdWc1pYUmxLQ2tLSUNBZ0lHbDBiMklLSUNBZ0lHTnZibU5oZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxemRXSnpZM0pwY0hScGIyNXpMbUZzWjI4dWRITTZNVE1LSUNBZ0lDOHZJSE5vZFhSa2IzZHVjeUE5SUVKdmVFMWhjRHhUWlhKMmFXTmxTMlY1TENCMWFXNTBOalErS0hzZ2EyVjVVSEpsWm1sNE9pQW5lQ2NnZlNrS0lDQWdJR0o1ZEdWalh6RWdMeThnSW5naUNpQWdJQ0J6ZDJGd0NpQWdJQ0JqYjI1allYUUtJQ0FnSUdSMWNBb2dJQ0FnWW5WeWVTQXlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pvek5nb2dJQ0FnTHk4Z1pXeHpaU0JwWmlBb2RHaHBjeTV6YUhWMFpHOTNibk1vZXlCaFpHUnlaWE56TENCcFpDQjlLUzVsZUdsemRITXBJSFJvYVhNdWMyaDFkR1J2ZDI1ektIc2dZV1JrY21WemN5d2dhV1FnZlNrdVpHVnNaWFJsS0NrS0lDQWdJR0p2ZUY5c1pXNEtJQ0FnSUdKMWNua2dNUW9nSUNBZ1lub2djMlYwVTJoMWRHUnZkMjVmWVdaMFpYSmZhV1pmWld4elpVQTJDaUFnSUNCa2RYQUtJQ0FnSUdKdmVGOWtaV3dLSUNBZ0lIQnZjQW9nSUNBZ1lpQnpaWFJUYUhWMFpHOTNibDloWm5SbGNsOXBabDlsYkhObFFEWUtDZ292THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem82VFc5amEwbHVabVZ5Wlc1alpWTjFZbk5qY21sd2RHbHZibk11YVhOVGFIVjBaRzkzYmx0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNtbHpVMmgxZEdSdmQyNDZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pvek9Rb2dJQ0FnTHk4Z1FHRmlhVzFsZEdodlpDaDdJSEpsWVdSdmJteDVPaUIwY25WbElIMHBDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnY0hWemFHbHVkQ0F6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeUNpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdhVzUwWTE4eElDOHZJRGdLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1ZFdsdWREWTBDaUFnSUNCaWRHOXBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pvME1Rb2dJQ0FnTHk4Z2NtVjBkWEp1SUhSb2FYTXVjMmgxZEdSdmQyNXpLSHNnWVdSa2NtVnpjeXdnYVdRZ2ZTa3VaWGhwYzNSekNpQWdJQ0JwZEc5aUNpQWdJQ0JqYjI1allYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pFekNpQWdJQ0F2THlCemFIVjBaRzkzYm5NZ1BTQkNiM2hOWVhBOFUyVnlkbWxqWlV0bGVTd2dkV2x1ZERZMFBpaDdJR3RsZVZCeVpXWnBlRG9nSjNnbklIMHBDaUFnSUNCaWVYUmxZMTh4SUM4dklDSjRJZ29nSUNBZ2MzZGhjQW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFhOMVluTmpjbWx3ZEdsdmJuTXVZV3huYnk1MGN6bzBNUW9nSUNBZ0x5OGdjbVYwZFhKdUlIUm9hWE11YzJoMWRHUnZkMjV6S0hzZ1lXUmtjbVZ6Y3l3Z2FXUWdmU2t1WlhocGMzUnpDaUFnSUNCaWIzaGZiR1Z1Q2lBZ0lDQmlkWEo1SURFS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTlwYm1abGNtVnVZMlV2ZEdWemRITXZiVzlqYXkxcGJtWmxjbVZ1WTJVdGMzVmljMk55YVhCMGFXOXVjeTVoYkdkdkxuUnpPak01Q2lBZ0lDQXZMeUJBWVdKcGJXVjBhRzlrS0hzZ2NtVmhaRzl1YkhrNklIUnlkV1VnZlNrS0lDQWdJSEIxYzJoaWVYUmxjeUF3ZURBd0NpQWdJQ0JwYm5Salh6TWdMeThnTUFvZ0lDQWdkVzVqYjNabGNpQXlDaUFnSUNCelpYUmlhWFFLSUNBZ0lHSjVkR1ZqWHpJZ0x5OGdNSGd4TlRGbU4yTTNOUW9nSUNBZ2MzZGhjQW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnNiMmNLSUNBZ0lHbHVkR05mTUNBdkx5QXhDaUFnSUNCeVpYUjFjbTRLQ2dvdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pvNlRXOWphMGx1Wm1WeVpXNWpaVk4xWW5OamNtbHdkR2x2Ym5NdVoyVjBVM1ZpYzJOeWFYQjBhVzl1VzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS1oyVjBVM1ZpYzJOeWFYQjBhVzl1T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxemRXSnpZM0pwY0hScGIyNXpMbUZzWjI4dWRITTZORFFLSUNBZ0lDOHZJRUJoWW1sdFpYUm9iMlFvZXlCeVpXRmtiMjVzZVRvZ2RISjFaU0I5S1FvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTWlBdkx5QTBNQW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ2MyMWhjblJmWTI5dWRISmhZM1J6TDNOMVluTmpjbWx3ZEdsdmJuTXZkSGx3WlhNdWRITTZPbE4xWW5OamNtbHdkR2x2Ymt0bGVRb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJsdVptVnlaVzVqWlM5MFpYTjBjeTl0YjJOckxXbHVabVZ5Wlc1alpTMXpkV0p6WTNKcGNIUnBiMjV6TG1Gc1oyOHVkSE02TVRJS0lDQWdJQzh2SUhOMVluTmpjbWx3ZEdsdmJuTWdQU0JDYjNoTllYQThVM1ZpYzJOeWFYQjBhVzl1UzJWNUxDQlRkV0p6WTNKcGNIUnBiMjVKYm1adlBpaDdJR3RsZVZCeVpXWnBlRG9nSjNNbklIMHBDaUFnSUNCaWVYUmxZMTh3SUM4dklDSnpJZ29nSUNBZ2MzZGhjQW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQmtkWEFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXBibVpsY21WdVkyVXZkR1Z6ZEhNdmJXOWpheTFwYm1abGNtVnVZMlV0YzNWaWMyTnlhWEIwYVc5dWN5NWhiR2R2TG5Sek9qUTJDaUFnSUNBdkx5QnBaaUFvSVhSb2FYTXVjM1ZpYzJOeWFYQjBhVzl1Y3loclpYa3BMbVY0YVhOMGN5a2dld29nSUNBZ1ltOTRYMnhsYmdvZ0lDQWdZblZ5ZVNBeENpQWdJQ0JpYm5vZ1oyVjBVM1ZpYzJOeWFYQjBhVzl1WDJGbWRHVnlYMmxtWDJWc2MyVkFNd29nSUNBZ2NHOXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmFXNW1aWEpsYm1ObEwzUmxjM1J6TDIxdlkyc3RhVzVtWlhKbGJtTmxMWE4xWW5OamNtbHdkR2x2Ym5NdVlXeG5ieTUwY3pvME55MDFNQW9nSUNBZ0x5OGdjbVYwZFhKdUlIc0tJQ0FnSUM4dklDQWdaWGhwYzNSek9pQm1ZV3h6WlN3Z2NtVmphWEJwWlc1ME9pQkhiRzlpWVd3dWVtVnliMEZrWkhKbGMzTXNJSE5sY25acFkyVkpSRG9nTUN3Z2MzUmhjblJFWVhSbE9pQXdMQ0JoYlc5MWJuUTZJREFzSUdsdWRHVnlkbUZzT2lBd0xDQmhjM05sZERvZ01Dd0tJQ0FnSUM4dklDQWdaMkYwWlVsRU9pQXdMQ0JzWVhOMFVHRjViV1Z1ZERvZ01Dd2djM1J5WldGck9pQXdMQ0JsYzJOeWIzZGxaRG9nTUN3S0lDQWdJQzh2SUgwS0lDQWdJSEIxYzJoaWVYUmxjeUJpWVhObE16SW9RVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQktRb0taMlYwVTNWaWMyTnlhWEIwYVc5dVgyRm1kR1Z5WDJsdWJHbHVaV1JmYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMmx1Wm1WeVpXNWpaUzkwWlhOMGN5OXRiMk5yTFdsdVptVnlaVzVqWlMxemRXSnpZM0pwY0hScGIyNXpMbUZzWjI4dWRITTZPazF2WTJ0SmJtWmxjbVZ1WTJWVGRXSnpZM0pwY0hScGIyNXpMbWRsZEZOMVluTmpjbWx3ZEdsdmJrQTBPZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzF6ZFdKelkzSnBjSFJwYjI1ekxtRnNaMjh1ZEhNNk5EUUtJQ0FnSUM4dklFQmhZbWx0WlhSb2IyUW9leUJ5WldGa2IyNXNlVG9nZEhKMVpTQjlLUW9nSUNBZ1lubDBaV05mTWlBdkx5QXdlREUxTVdZM1l6YzFDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lHeHZad29nSUNBZ2FXNTBZMTh3SUM4dklERUtJQ0FnSUhKbGRIVnliZ29LWjJWMFUzVmljMk55YVhCMGFXOXVYMkZtZEdWeVgybG1YMlZzYzJWQU16b0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pVeUNpQWdJQ0F2THlCamIyNXpkQ0JwYm1adklEMGdZMnh2Ym1Vb2RHaHBjeTV6ZFdKelkzSnBjSFJwYjI1ektHdGxlU2t1ZG1Gc2RXVXBDaUFnSUNCaWIzaGZaMlYwQ2lBZ0lDQmhjM05sY25RZ0x5OGdRbTk0SUcxMWMzUWdhR0YyWlNCMllXeDFaUW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwybHVabVZ5Wlc1alpTOTBaWE4wY3k5dGIyTnJMV2x1Wm1WeVpXNWpaUzF6ZFdKelkzSnBjSFJwYjI1ekxtRnNaMjh1ZEhNNk5UUUtJQ0FnSUM4dklHVjRhWE4wY3pvZ2RISjFaU3dnY21WamFYQnBaVzUwT2lCcGJtWnZMbkpsWTJsd2FXVnVkQ3dnYzJWeWRtbGpaVWxFT2lCcGJtWnZMbk5sY25acFkyVkpSQ3dnYzNSaGNuUkVZWFJsT2lCcGJtWnZMbk4wWVhKMFJHRjBaU3dnWVcxdmRXNTBPaUJwYm1adkxtRnRiM1Z1ZEN3S0lDQWdJR1IxY0FvZ0lDQWdaWGgwY21GamRDQXdJRE15Q2lBZ0lDQmthV2NnTVFvZ0lDQWdaWGgwY21GamRDQXpNaUE0Q2lBZ0lDQmthV2NnTWdvZ0lDQWdaWGgwY21GamRDQTBNQ0E0Q2lBZ0lDQmthV2NnTXdvZ0lDQWdaWGgwY21GamRDQTBPQ0E0Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZhVzVtWlhKbGJtTmxMM1JsYzNSekwyMXZZMnN0YVc1bVpYSmxibU5sTFhOMVluTmpjbWx3ZEdsdmJuTXVZV3huYnk1MGN6bzFOUW9nSUNBZ0x5OGdhVzUwWlhKMllXdzZJR2x1Wm04dWFXNTBaWEoyWVd3c0lHRnpjMlYwT2lCcGJtWnZMbUZ6YzJWMExDQm5ZWFJsU1VRNklHbHVabTh1WjJGMFpVbEVMQ0JzWVhOMFVHRjViV1Z1ZERvZ2FXNW1ieTVzWVhOMFVHRjViV1Z1ZEN3Z2MzUnlaV0ZyT2lCcGJtWnZMbk4wY21WaGF5d0tJQ0FnSUdScFp5QTBDaUFnSUNCbGVIUnlZV04wSURVMklEZ0tJQ0FnSUdScFp5QTFDaUFnSUNCbGVIUnlZV04wSURZMElEZ0tJQ0FnSUdScFp5QTJDaUFnSUNCbGVIUnlZV04wSURjeUlEZ0tJQ0FnSUdScFp5QTNDaUFnSUNCbGVIUnlZV04wSURnd0lEZ0tJQ0FnSUdScFp5QTRDaUFnSUNCbGVIUnlZV04wSURnNElEZ0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pVMkNpQWdJQ0F2THlCbGMyTnliM2RsWkRvZ2FXNW1ieTVsYzJOeWIzZGxaQ3dLSUNBZ0lIVnVZMjkyWlhJZ09Rb2dJQ0FnWlhoMGNtRmpkQ0E1TmlBNENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem8xTXkwMU53b2dJQ0FnTHk4Z2NtVjBkWEp1SUhzS0lDQWdJQzh2SUNBZ1pYaHBjM1J6T2lCMGNuVmxMQ0J5WldOcGNHbGxiblE2SUdsdVptOHVjbVZqYVhCcFpXNTBMQ0J6WlhKMmFXTmxTVVE2SUdsdVptOHVjMlZ5ZG1salpVbEVMQ0J6ZEdGeWRFUmhkR1U2SUdsdVptOHVjM1JoY25SRVlYUmxMQ0JoYlc5MWJuUTZJR2x1Wm04dVlXMXZkVzUwTEFvZ0lDQWdMeThnSUNCcGJuUmxjblpoYkRvZ2FXNW1ieTVwYm5SbGNuWmhiQ3dnWVhOelpYUTZJR2x1Wm04dVlYTnpaWFFzSUdkaGRHVkpSRG9nYVc1bWJ5NW5ZWFJsU1VRc0lHeGhjM1JRWVhsdFpXNTBPaUJwYm1adkxteGhjM1JRWVhsdFpXNTBMQ0J6ZEhKbFlXczZJR2x1Wm04dWMzUnlaV0ZyTEFvZ0lDQWdMeThnSUNCbGMyTnliM2RsWkRvZ2FXNW1ieTVsYzJOeWIzZGxaQ3dLSUNBZ0lDOHZJSDBLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlRGd3Q2lBZ0lDQjFibU52ZG1WeUlERXdDaUFnSUNCamIyNWpZWFFLSUNBZ0lIVnVZMjkyWlhJZ09Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCMWJtTnZkbVZ5SURnS0lDQWdJR052Ym1OaGRBb2dJQ0FnZFc1amIzWmxjaUEzQ2lBZ0lDQmpiMjVqWVhRS0lDQWdJSFZ1WTI5MlpYSWdOZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQjFibU52ZG1WeUlEVUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ2RXNWpiM1psY2lBMENpQWdJQ0JqYjI1allYUUtJQ0FnSUhWdVkyOTJaWElnTXdvZ0lDQWdZMjl1WTJGMENpQWdJQ0IxYm1OdmRtVnlJRElLSUNBZ0lHTnZibU5oZEFvZ0lDQWdjM2RoY0FvZ0lDQWdZMjl1WTJGMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12YVc1bVpYSmxibU5sTDNSbGMzUnpMMjF2WTJzdGFXNW1aWEpsYm1ObExYTjFZbk5qY21sd2RHbHZibk11WVd4bmJ5NTBjem8wTkFvZ0lDQWdMeThnUUdGaWFXMWxkR2h2WkNoN0lISmxZV1J2Ym14NU9pQjBjblZsSUgwcENpQWdJQ0JpSUdkbGRGTjFZbk5qY21sd2RHbHZibDloWm5SbGNsOXBibXhwYm1Wa1gzTnRZWEowWDJOdmJuUnlZV04wY3k5cGJtWmxjbVZ1WTJVdmRHVnpkSE12Ylc5amF5MXBibVpsY21WdVkyVXRjM1ZpYzJOeWFYQjBhVzl1Y3k1aGJHZHZMblJ6T2pwTmIyTnJTVzVtWlhKbGJtTmxVM1ZpYzJOeWFYQjBhVzl1Y3k1blpYUlRkV0p6WTNKcGNIUnBiMjVBTkFvPSIsImNsZWFyIjoiSTNCeVlXZHRZU0IyWlhKemFXOXVJREV4Q2lOd2NtRm5iV0VnZEhsd1pYUnlZV05ySUdaaGJITmxDZ292THlCQVlXeG5iM0poYm1SbWIzVnVaR0YwYVc5dUwyRnNaMjl5WVc1a0xYUjVjR1Z6WTNKcGNIUXZZbUZ6WlMxamIyNTBjbUZqZEM1a0xuUnpPanBDWVhObFEyOXVkSEpoWTNRdVkyeGxZWEpUZEdGMFpWQnliMmR5WVcwb0tTQXRQaUIxYVc1ME5qUTZDbTFoYVc0NkNpQWdJQ0J3ZFhOb2FXNTBJREVLSUNBZ0lISmxkSFZ5YmdvPSJ9LCJieXRlQ29kZSI6eyJhcHByb3ZhbCI6IkN5QUVBUWdvQUNZREFYTUJlQVFWSDN4MU1SdEJBRGt4R1JSRU1SaEVnZ1lFVlpDTlB3U2krL0wvQkhPQm1pUUV1VVJHbmdRTmFrZWpCQ1c0RXFjMkdnQ09CZ0FKQUY0QWhBQ2ZBTjBCQkFBeEdSUXhHQlFRUXpZYUFVa1ZKQkpFTmhvQ1NSV0JJQkpFTmhvRFNSVWpFa1FYTmhvRVNSVWpFa1FYTWdkSlR3TVdUd1JNVUU4Q0ZsQWlGa3hMQVZCUEF4WlFKUlpNU3dGUVN3RlFUd01XVUU4Q1VFeFFLRThDVUV5L0lrTTJHZ0ZKRlNRU1JESUhLRThDVUV3V1N3R0JVRThDdTBtK1NJRllXeUlJRm9GWVRMc2lRellhQVVrVkpCSkVOaG9DU1JVakVrUW9Ud0pRZ1ZCUEFyc2lReVUyR2dGSkZZRWdFa1EyR2dKSkZTTVNSQmMyR2dOSkZTSVNSQ1ZUUVFBS0ZsQXBURkFpRnI4aVF4WlFLVXhRU1VVQ3ZVVUJRZi93U2J4SVF2L3FOaG9CU1JXQklCSkVOaG9DU1JVakVrUVhGbEFwVEZDOVJRR0FBUUFsVHdKVUtreFFzQ0pETmhvQlNSVWtFa1FvVEZCSnZVVUJRQUJ5U0lCcEFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBS2t4UXNDSkR2a1JKVndBZ1N3RlhJQWhMQWxjb0NFc0RWekFJU3dSWE9BaExCVmRBQ0VzR1YwZ0lTd2RYVUFoTENGZFlDRThKVjJBSWdBR0FUd3BRVHdsUVR3aFFUd2RRVHdaUVR3VlFUd1JRVHdOUVR3SlFURkJDLzZRPSIsImNsZWFyIjoiQzRFQlF3PT0ifSwiY29tcGlsZXJJbmZvIjp7ImNvbXBpbGVyIjoicHV5YSIsImNvbXBpbGVyVmVyc2lvbiI6eyJtYWpvciI6NSwibWlub3IiOjEwLCJwYXRjaCI6MSwiY29tbWl0SGFzaCI6bnVsbH19LCJldmVudHMiOltdLCJ0ZW1wbGF0ZVZhcmlhYmxlcyI6e30sInNjcmF0Y2hWYXJpYWJsZXMiOnt9fQ==";
    }

}

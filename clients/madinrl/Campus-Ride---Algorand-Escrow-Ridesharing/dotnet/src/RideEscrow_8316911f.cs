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

namespace Arc56.Generated.madinrl.Campus_Ride___Algorand_Escrow_Ridesharing.RideEscrow_8316911f
{


    public class RideEscrowProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public RideEscrowProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
            public class RideState : AVMObjectType
            {
                public Algorand.Address Rider { get; set; }

                public Algorand.Address Driver { get; set; }

                public ulong Amount { get; set; }

                public byte Status { get; set; }

                public ulong Round { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRider = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vRider.From(Rider);
                    ret.AddRange(vRider.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vDriver = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vDriver.From(Driver);
                    ret.AddRange(vDriver.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAmount = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vAmount.From(Amount);
                    ret.AddRange(vAmount.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStatus = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint8");
                    vStatus.From(Status);
                    ret.AddRange(vStatus.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRound = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vRound.From(Round);
                    ret.AddRange(vRound.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static RideState Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var ret = new RideState();
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRider = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vRider.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueRider = vRider.ToValue();
                    if (valueRider is Algorand.Address vRiderValue) { ret.Rider = vRiderValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vDriver = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vDriver.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueDriver = vDriver.ToValue();
                    if (valueDriver is Algorand.Address vDriverValue) { ret.Driver = vDriverValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vAmount = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vAmount.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueAmount = vAmount.ToValue();
                    if (valueAmount is ulong vAmountValue) { ret.Amount = vAmountValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStatus = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint8");
                    count = vStatus.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStatus = vStatus.ToValue();
                    if (valueStatus is byte vStatusValue) { ret.Status = vStatusValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vRound = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vRound.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueRound = vRound.ToValue();
                    if (valueRound is ulong vRoundValue) { ret.Round = vRoundValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as RideState);
                }
                public bool Equals(RideState? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(RideState left, RideState right)
                {
                    return EqualityComparer<RideState>.Default.Equals(left, right);
                }
                public static bool operator !=(RideState left, RideState right)
                {
                    return !(left == right);
                }

            }

        }

        public class Events
        {
            public class BookedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 177, 122, 236, 97 };
                public const string Signature = "Booked(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static BookedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new BookedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class CancelledEvent
            {
                public static readonly byte[] Selector = new byte[4] { 80, 124, 252, 25 };
                public const string Signature = "Cancelled(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static CancelledEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new CancelledEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class StartedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 168, 218, 94, 217 };
                public const string Signature = "Started(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static StartedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new StartedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class DroppedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 18, 158, 204, 42 };
                public const string Signature = "Dropped(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static DroppedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new DroppedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class CompletedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 183, 12, 142, 56 };
                public const string Signature = "Completed(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static CompletedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new CompletedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class ClaimedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 154, 240, 41, 195 };
                public const string Signature = "Claimed(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static ClaimedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ClaimedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class DisputedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 243, 94, 106, 96 };
                public const string Signature = "Disputed(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static DisputedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new DisputedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class ResolvedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 205, 6, 37, 32 };
                public const string Signature = "Resolved(string,address,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public string Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }
                public Algorand.Address Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static ResolvedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ResolvedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    var indexField1 = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vField1.Decode(eventData.Skip(indexField1).ToArray());
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is string vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is Algorand.Address vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="timeout_rounds"> </param>
        /// <param name="dispute_timeout_rounds"> </param>
        public async Task Create(ulong timeout_rounds, ulong dispute_timeout_rounds, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 148, 121, 255, 99 };
            var timeout_roundsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); timeout_roundsAbi.From(timeout_rounds);
            var dispute_timeout_roundsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); dispute_timeout_roundsAbi.From(dispute_timeout_rounds);

            var result = await base.CallApp(new List<object> { abiHandle, timeout_roundsAbi, dispute_timeout_roundsAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Create_Transactions(ulong timeout_rounds, ulong dispute_timeout_rounds, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 148, 121, 255, 99 };
            var timeout_roundsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); timeout_roundsAbi.From(timeout_rounds);
            var dispute_timeout_roundsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); dispute_timeout_roundsAbi.From(dispute_timeout_rounds);

            return await base.MakeTransactionList(new List<object> { abiHandle, timeout_roundsAbi, dispute_timeout_roundsAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="new_admin"> </param>
        public async Task SetAdmin(Address new_admin, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            int _acctRefBase = _tx_accounts.Count;
            _tx_accounts.AddRange(new List<Address> { new_admin });
            byte new_adminRefIndex = (byte)(_acctRefBase + 0 + 1);
            byte[] abiHandle = { 121, 123, 164, 182 };
            var new_adminAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); new_adminAbi.From(new_admin);

            var result = await base.CallApp(new List<object> { abiHandle, new_adminRefIndex }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetAdmin_Transactions(Address new_admin, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            int _acctRefBase = _tx_accounts.Count;
            _tx_accounts.AddRange(new List<Address> { new_admin });
            byte new_adminRefIndex = (byte)(_acctRefBase + 0 + 1);
            byte[] abiHandle = { 121, 123, 164, 182 };
            var new_adminAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); new_adminAbi.From(new_admin);

            return await base.MakeTransactionList(new List<object> { abiHandle, new_adminRefIndex }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task<Structs.RideState> GetRide(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 48, 95, 233, 22 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.SimApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            return Structs.RideState.Parse(lastLogBytes.Skip(4).ToArray());

        }

        public async Task<List<Transaction>> GetRide_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 48, 95, 233, 22 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="ride_id"> </param>
        /// <param name="driver"> </param>
        /// <param name="pay"> </param>
        public async Task BookTrip(PaymentTransaction pay, string ride_id, Algorand.Address driver, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            _tx_transactions.AddRange(new List<Transaction> { pay });
            byte[] abiHandle = { 55, 53, 161, 15 };
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);
            var driverAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); driverAbi.From(driver);

            var result = await base.CallApp(new List<object> { abiHandle, ride_idAbi, driverAbi, pay }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> BookTrip_Transactions(PaymentTransaction pay, string ride_id, Algorand.Address driver, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            _tx_transactions.AddRange(new List<Transaction> { pay });
            byte[] abiHandle = { 55, 53, 161, 15 };
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);
            var driverAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); driverAbi.From(driver);

            return await base.MakeTransactionList(new List<object> { abiHandle, ride_idAbi, driverAbi, pay }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task CancelTrip(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 242, 78, 148, 203 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> CancelTrip_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 242, 78, 148, 203 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task StartRide(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 129, 48, 195, 101 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> StartRide_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 129, 48, 195, 101 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task MarkDropoff(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 190, 208, 71, 37 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> MarkDropoff_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 190, 208, 71, 37 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task ConfirmComplete(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 73, 191, 149, 30 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> ConfirmComplete_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 73, 191, 149, 30 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task ClaimAfterTimeout(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 175, 215, 80, 62 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> ClaimAfterTimeout_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 175, 215, 80, 62 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task RaiseDispute(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 162, 147, 18, 98 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> RaiseDispute_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 162, 147, 18, 98 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        /// <param name="pay_driver"> </param>
        public async Task ResolveDispute(Algorand.Address rider, string ride_id, bool pay_driver, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 100, 140, 158, 202 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);
            var pay_driverAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); pay_driverAbi.From(pay_driver);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi, pay_driverAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> ResolveDispute_Transactions(Algorand.Address rider, string ride_id, bool pay_driver, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 100, 140, 158, 202 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);
            var pay_driverAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); pay_driverAbi.From(pay_driver);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi, pay_driverAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="rider"> </param>
        /// <param name="ride_id"> </param>
        public async Task ReclaimAfterDisputeTimeout(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 96, 58, 206, 141 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            var result = await base.CallApp(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> ReclaimAfterDisputeTimeout_Transactions(Algorand.Address rider, string ride_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 96, 58, 206, 141 };
            var riderAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); riderAbi.From(rider);
            var ride_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); ride_idAbi.From(ride_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, riderAbi, ride_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiUmlkZUVzY3JvdyIsImRlc2MiOm51bGwsIm5ldHdvcmtzIjp7fSwic3RydWN0cyI6eyJSaWRlU3RhdGUiOlt7Im5hbWUiOiJyaWRlciIsInR5cGUiOiJhZGRyZXNzIn0seyJuYW1lIjoiZHJpdmVyIiwidHlwZSI6ImFkZHJlc3MifSx7Im5hbWUiOiJhbW91bnQiLCJ0eXBlIjoidWludDY0In0seyJuYW1lIjoic3RhdHVzIiwidHlwZSI6InVpbnQ4In0seyJuYW1lIjoicm91bmQiLCJ0eXBlIjoidWludDY0In1dfSwiTWV0aG9kcyI6W3sibmFtZSI6ImNyZWF0ZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJ0aW1lb3V0X3JvdW5kcyIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZGlzcHV0ZV90aW1lb3V0X3JvdW5kcyIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOlsiTm9PcCJdLCJjYWxsIjpbXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJzZXRfYWRtaW4iLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYWNjb3VudCIsInN0cnVjdCI6bnVsbCwibmFtZSI6Im5ld19hZG1pbiIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJnZXRfcmlkZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoicmlkZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJpZGVfaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoiKGFkZHJlc3MsYWRkcmVzcyx1aW50NjQsdWludDgsdWludDY0KSIsInN0cnVjdCI6IlJpZGVTdGF0ZSIsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOnRydWUsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiYm9va190cmlwIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJpZGVfaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJkcml2ZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InBheSIsInN0cnVjdCI6bnVsbCwibmFtZSI6InBheSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiQm9va2VkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQ0IiwiZGVzYyI6bnVsbH1dfV0sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiY2FuY2VsX3RyaXAiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJpZGVyIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJyaWRlX2lkIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOlt7Im5hbWUiOiJDYW5jZWxsZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJzdGFydF9yaWRlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJyaWRlciIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoicmlkZV9pZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiU3RhcnRlZCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkNCIsImRlc2MiOm51bGx9XX1dLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6Im1hcmtfZHJvcG9mZiIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoicmlkZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJpZGVfaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W3sibmFtZSI6IkRyb3BwZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJjb25maXJtX2NvbXBsZXRlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJyaWRlciIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoicmlkZV9pZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiQ29tcGxldGVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQ0IiwiZGVzYyI6bnVsbH1dfV0sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiY2xhaW1fYWZ0ZXJfdGltZW91dCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoicmlkZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJpZGVfaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W3sibmFtZSI6IkNsYWltZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJyYWlzZV9kaXNwdXRlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJyaWRlciIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoicmlkZV9pZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiRGlzcHV0ZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJyZXNvbHZlX2Rpc3B1dGUiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJpZGVyIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJyaWRlX2lkIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJib29sIiwic3RydWN0IjpudWxsLCJuYW1lIjoicGF5X2RyaXZlciIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiUmVzb2x2ZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJyZWNsYWltX2FmdGVyX2Rpc3B1dGVfdGltZW91dCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoicmlkZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJpZGVfaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W3sibmFtZSI6IkNhbmNlbGxlZCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkNCIsImRlc2MiOm51bGx9XX1dLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19XSwic3RhdGUiOnsic2NoZW1hIjp7Imdsb2JhbCI6eyJpbnRzIjoyLCJieXRlcyI6MX0sImxvY2FsIjp7ImludHMiOjAsImJ5dGVzIjowfX0sImtleXMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9fSwibWFwcyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH19fSwiYmFyZUFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6W119LCJzb3VyY2VJbmZvIjp7ImFwcHJvdmFsIjp7InNvdXJjZUluZm8iOlt7InBjIjpbNjI4XSwiZXJyb3JNZXNzYWdlIjoiQWRtaW4gY2Fubm90IGJlIHplcm8gYWRkcmVzcyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE1OTddLCJlcnJvck1lc3NhZ2UiOiJEaXNwdXRlIHRpbWVvdXQgaGFzIG5vdCBlbGFwc2VkIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNjAwXSwiZXJyb3JNZXNzYWdlIjoiRGlzcHV0ZSB0aW1lb3V0IHJvdW5kcyBtdXN0IGJlIGdyZWF0ZXIgdGhhbiAwIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNzMxXSwiZXJyb3JNZXNzYWdlIjoiRHJpdmVyIGNhbm5vdCBiZSByaWRlciIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzgyMyw4MzUsODQ1LDkxMiw5MjksOTM0LDkzOSwxMDAzLDEwMjEsMTAyNiwxMTIwLDExMzAsMTIxMywxMjQ1LDEzNjcsMTM3MiwxMzc3LDE0NTcsMTQ2OCwxNTk5LDE2MDldLCJlcnJvck1lc3NhZ2UiOiJJbmRleCBhY2Nlc3MgaXMgb3V0IG9mIGJvdW5kcyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE4MCwyMTMsMjU2LDI4OSwzMjIsMzU1LDM4OCw0MjEsNDU0LDQ5Nyw1MzksNTYyXSwiZXJyb3JNZXNzYWdlIjoiT25Db21wbGV0aW9uIGlzIG5vdCBOb09wIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTQ0N10sImVycm9yTWVzc2FnZSI6Ik9ubHkgYWRtaW4gY2FuIHJlc29sdmUgZGlzcHV0ZSIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzYyMl0sImVycm9yTWVzc2FnZSI6Ik9ubHkgY3JlYXRvciBjYW4gc2V0IGFkbWluIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTIyMF0sImVycm9yTWVzc2FnZSI6Ik9ubHkgZHJpdmVyIGNhbiBjbGFpbSBhZnRlciB0aW1lb3V0IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTAxMF0sImVycm9yTWVzc2FnZSI6Ik9ubHkgZHJpdmVyIGNhbiBtYXJrIGRyb3BvZmYiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls5MTldLCJlcnJvck1lc3NhZ2UiOiJPbmx5IGRyaXZlciBjYW4gc3RhcnQgcmlkZSIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzEwOThdLCJlcnJvck1lc3NhZ2UiOiJPbmx5IHJpZGVyIGNhbiBjb25maXJtIGNvbXBsZXRpb24iLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxMzM1XSwiZXJyb3JNZXNzYWdlIjoiT25seSByaWRlciBjYW4gcmFpc2UgZGlzcHV0ZSIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE1NzVdLCJlcnJvck1lc3NhZ2UiOiJPbmx5IHJpZGVyIGNhbiByZWNsYWltIGFmdGVyIGRpc3B1dGUgdGltZW91dCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzgzMV0sImVycm9yTWVzc2FnZSI6Ik9ubHkgcmlkZXIgb3IgZHJpdmVyIGNhbiBjYW5jZWwiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls3MjVdLCJlcnJvck1lc3NhZ2UiOiJQYXltZW50IGFtb3VudCBiZWxvdyBtaW5pbXVtIGZhcmUgKyBNQlIiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls3MDBdLCJlcnJvck1lc3NhZ2UiOiJQYXltZW50IGNsb3NlX3JlbWFpbmRlcl90byBtdXN0IGJlIHplcm8gYWRkcmVzcyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzY4NF0sImVycm9yTWVzc2FnZSI6IlBheW1lbnQgcmVjZWl2ZXIgbXVzdCBiZSBhcHAgYWRkcmVzcyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzcwOF0sImVycm9yTWVzc2FnZSI6IlBheW1lbnQgcmVrZXlfdG8gbXVzdCBiZSB6ZXJvIGFkZHJlc3MiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls2OTJdLCJlcnJvck1lc3NhZ2UiOiJQYXltZW50IHNlbmRlciBtdXN0IGJlIHRyYW5zYWN0aW9uIHNlbmRlciIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzY3Nl0sImVycm9yTWVzc2FnZSI6IlBheW1lbnQgdHJhbnNhY3Rpb24gbXVzdCBpbW1lZGlhdGVseSBwcmVjZWRlIGFwcGxpY2F0aW9uIGNhbGwiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls2NjZdLCJlcnJvck1lc3NhZ2UiOiJSaWRlIGFscmVhZHkgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTM0OV0sImVycm9yTWVzc2FnZSI6IlJpZGUgY2Fubm90IGJlIGRpc3B1dGVkIGluIGN1cnJlbnQgc3RhdHVzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNjQ3LDc5OSw5MDQsOTk1LDEwODYsMTIwNSwxMzIzLDE0MzYsMTU2Nl0sImVycm9yTWVzc2FnZSI6IlJpZGUgZG9lcyBub3QgZXhpc3QiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls4MTAsOTI2XSwiZXJyb3JNZXNzYWdlIjoiUmlkZSBpcyBub3QgaW4gQk9PS0VEIHN0YXR1cyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE0NTUsMTU4M10sImVycm9yTWVzc2FnZSI6IlJpZGUgaXMgbm90IGluIERJU1BVVEVEIHN0YXR1cyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzEwMThdLCJlcnJvck1lc3NhZ2UiOiJSaWRlIGlzIG5vdCBpbiBTVEFSVEVEIHN0YXR1cyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzExMTZdLCJlcnJvck1lc3NhZ2UiOiJSaWRlIG11c3QgYmUgU1RBUlRFRCBvciBEUk9QUEVEIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTIyOF0sImVycm9yTWVzc2FnZSI6IlJpZGUgbXVzdCBiZSBpbiBEUk9QUEVEIHN0YXR1cyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzEzNjNdLCJlcnJvck1lc3NhZ2UiOiJUaW1lb3V0IGhhcyBhbHJlYWR5IGVsYXBzZWQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxMjQyXSwiZXJyb3JNZXNzYWdlIjoiVGltZW91dCBoYXMgbm90IGVsYXBzZWQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls1OTddLCJlcnJvck1lc3NhZ2UiOiJUaW1lb3V0IHJvdW5kcyBtdXN0IGJlIGdyZWF0ZXIgdGhhbiAwIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNzE0XSwiZXJyb3JNZXNzYWdlIjoiVHJhbnNhY3Rpb24gcmVrZXlfdG8gbXVzdCBiZSB6ZXJvIGFkZHJlc3MiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls1NjZdLCJlcnJvck1lc3NhZ2UiOiJjYW4gb25seSBjYWxsIHdoZW4gY3JlYXRpbmciLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxODMsMjE2LDI1OSwyOTIsMzI1LDM1OCwzOTEsNDI0LDQ1Nyw1MDAsNTQyXSwiZXJyb3JNZXNzYWdlIjoiY2FuIG9ubHkgY2FsbCB3aGVuIG5vdCBjcmVhdGluZyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE0NDVdLCJlcnJvck1lc3NhZ2UiOiJjaGVjayBzZWxmLmFkbWluIGV4aXN0cyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE1OTRdLCJlcnJvck1lc3NhZ2UiOiJjaGVjayBzZWxmLmRpc3B1dGVfdGltZW91dF9yb3VuZHMgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNjQ5LDgwNSw5MDcsOTk4LDEwOTIsMTIwOCwxMzI5LDE0MzksMTU2OV0sImVycm9yTWVzc2FnZSI6ImNoZWNrIHNlbGYucmlkZXMgZW50cnkgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTIzOSwxMzYwXSwiZXJyb3JNZXNzYWdlIjoiY2hlY2sgc2VsZi50aW1lb3V0X3JvdW5kcyBleGlzdHMiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxOTcsMjMwLDI3MywzMDYsMzM5LDM3Miw0MDUsNDM4LDQ2Myw1MTRdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIGFycmF5IGxlbmd0aCBoZWFkZXIiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyNDVdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC5ib29sIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjA0LDIzNywyODAsMzEzLDM0NiwzNzksNDEyLDQ0NSw0NzAsNTIxXSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQuZHluYW1pY19hcnJheTxhcmM0LnVpbnQ4PiIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE5MSwyMjQsMjY3LDMwMCwzMzMsMzY2LDM5OSw0MzIsNDc4LDUwOF0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBhcmM0LnN0YXRpY19hcnJheTxhcmM0LnVpbnQ4LCAzMj4iLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls1NzUsNTg1XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQudWludDY0IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNTUwXSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQudWludDgiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls0ODhdLCJlcnJvck1lc3NhZ2UiOiJ0cmFuc2FjdGlvbiB0eXBlIGlzIHBheSIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH1dLCJwY09mZnNldE1ldGhvZCI6Im5vbmUifSwiY2xlYXIiOnsic291cmNlSW5mbyI6W10sInBjT2Zmc2V0TWV0aG9kIjoibm9uZSJ9fSwic291cmNlIjp7ImFwcHJvdmFsIjoiSTNCeVlXZHRZU0IyWlhKemFXOXVJREV3Q2lOd2NtRm5iV0VnZEhsd1pYUnlZV05ySUdaaGJITmxDZ292THlCemJXRnlkRjlqYjI1MGNtRmpkSE11Y21sa1pWOWxjMk55YjNjdVkyOXVkSEpoWTNRdVVtbGtaVVZ6WTNKdmR5NWZYMkZzWjI5d2VWOWxiblJ5ZVhCdmFXNTBYM2RwZEdoZmFXNXBkQ2dwSUMwK0lIVnBiblEyTkRvS2JXRnBiam9LSUNBZ0lHbHVkR05pYkc5amF5QXhJREFnTWlBek1pQTBOemN3TUFvZ0lDQWdZbmwwWldOaWJHOWpheUF3ZURBd05HRWdJbUZrYldsdUlpQWlkR2x0Wlc5MWRGOXliM1Z1WkhNaUlDSmthWE53ZFhSbFgzUnBiV1Z2ZFhSZmNtOTFibVJ6SWlBd2VEVXdOMk5tWXpFNUNpQWdJQ0IwZUc0Z1FYQndiR2xqWVhScGIyNUpSQW9nSUNBZ1ltNTZJRzFoYVc1ZllXWjBaWEpmYVdaZlpXeHpaVUF5Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk16a0tJQ0FnSUM4dklITmxiR1l1WVdSdGFXNGdQU0JCWTJOdmRXNTBLQ2tLSUNBZ0lHSjVkR1ZqWHpFZ0x5OGdJbUZrYldsdUlnb2dJQ0FnWjJ4dlltRnNJRnBsY205QlpHUnlaWE56Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qUXdDaUFnSUNBdkx5QnpaV3htTG5ScGJXVnZkWFJmY205MWJtUnpJRDBnVlVsdWREWTBLREFwQ2lBZ0lDQmllWFJsWTE4eUlDOHZJQ0owYVcxbGIzVjBYM0p2ZFc1a2N5SUtJQ0FnSUdsdWRHTmZNU0F2THlBd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPalF4Q2lBZ0lDQXZMeUJ6Wld4bUxtUnBjM0IxZEdWZmRHbHRaVzkxZEY5eWIzVnVaSE1nUFNCVlNXNTBOalFvTUNrS0lDQWdJR0o1ZEdWalh6TWdMeThnSW1ScGMzQjFkR1ZmZEdsdFpXOTFkRjl5YjNWdVpITWlDaUFnSUNCcGJuUmpYekVnTHk4Z01Bb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtDbTFoYVc1ZllXWjBaWEpmYVdaZlpXeHpaVUF5T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qTXpDaUFnSUNBdkx5QmpiR0Z6Y3lCU2FXUmxSWE5qY205M0tFRlNRelJEYjI1MGNtRmpkQ2s2Q2lBZ0lDQjBlRzRnVG5WdFFYQndRWEpuY3dvZ0lDQWdZbm9nYldGcGJsOWhablJsY2w5cFpsOWxiSE5sUURFM0NpQWdJQ0J3ZFhOb1lubDBaWE56SURCNE9UUTNPV1ptTmpNZ01IZzNPVGRpWVRSaU5pQXdlRE13TldabE9URTJJREI0TXpjek5XRXhNR1lnTUhobU1qUmxPVFJqWWlBd2VEZ3hNekJqTXpZMUlEQjRZbVZrTURRM01qVWdNSGcwT1dKbU9UVXhaU0F3ZUdGbVpEYzFNRE5sSURCNFlUSTVNekV5TmpJZ01IZzJORGhqT1dWallTQXdlRFl3TTJGalpUaGtJQzh2SUcxbGRHaHZaQ0FpWTNKbFlYUmxLSFZwYm5RMk5DeDFhVzUwTmpRcGRtOXBaQ0lzSUcxbGRHaHZaQ0FpYzJWMFgyRmtiV2x1S0dGalkyOTFiblFwZG05cFpDSXNJRzFsZEdodlpDQWlaMlYwWDNKcFpHVW9ZV1JrY21WemN5eHpkSEpwYm1jcEtHRmtaSEpsYzNNc1lXUmtjbVZ6Y3l4MWFXNTBOalFzZFdsdWREZ3NkV2x1ZERZMEtTSXNJRzFsZEdodlpDQWlZbTl2YTE5MGNtbHdLSE4wY21sdVp5eGhaR1J5WlhOekxIQmhlU2wyYjJsa0lpd2diV1YwYUc5a0lDSmpZVzVqWld4ZmRISnBjQ2hoWkdSeVpYTnpMSE4wY21sdVp5bDJiMmxrSWl3Z2JXVjBhRzlrSUNKemRHRnlkRjl5YVdSbEtHRmtaSEpsYzNNc2MzUnlhVzVuS1hadmFXUWlMQ0J0WlhSb2IyUWdJbTFoY210ZlpISnZjRzltWmloaFpHUnlaWE56TEhOMGNtbHVaeWwyYjJsa0lpd2diV1YwYUc5a0lDSmpiMjVtYVhKdFgyTnZiWEJzWlhSbEtHRmtaSEpsYzNNc2MzUnlhVzVuS1hadmFXUWlMQ0J0WlhSb2IyUWdJbU5zWVdsdFgyRm1kR1Z5WDNScGJXVnZkWFFvWVdSa2NtVnpjeXh6ZEhKcGJtY3BkbTlwWkNJc0lHMWxkR2h2WkNBaWNtRnBjMlZmWkdsemNIVjBaU2hoWkdSeVpYTnpMSE4wY21sdVp5bDJiMmxrSWl3Z2JXVjBhRzlrSUNKeVpYTnZiSFpsWDJScGMzQjFkR1VvWVdSa2NtVnpjeXh6ZEhKcGJtY3NZbTl2YkNsMmIybGtJaXdnYldWMGFHOWtJQ0p5WldOc1lXbHRYMkZtZEdWeVgyUnBjM0IxZEdWZmRHbHRaVzkxZENoaFpHUnlaWE56TEhOMGNtbHVaeWwyYjJsa0lnb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Bb2dJQ0FnYldGMFkyZ2diV0ZwYmw5amNtVmhkR1ZmY205MWRHVkFOU0J0WVdsdVgzTmxkRjloWkcxcGJsOXliM1YwWlVBMklHMWhhVzVmWjJWMFgzSnBaR1ZmY205MWRHVkFOeUJ0WVdsdVgySnZiMnRmZEhKcGNGOXliM1YwWlVBNElHMWhhVzVmWTJGdVkyVnNYM1J5YVhCZmNtOTFkR1ZBT1NCdFlXbHVYM04wWVhKMFgzSnBaR1ZmY205MWRHVkFNVEFnYldGcGJsOXRZWEpyWDJSeWIzQnZabVpmY205MWRHVkFNVEVnYldGcGJsOWpiMjVtYVhKdFgyTnZiWEJzWlhSbFgzSnZkWFJsUURFeUlHMWhhVzVmWTJ4aGFXMWZZV1owWlhKZmRHbHRaVzkxZEY5eWIzVjBaVUF4TXlCdFlXbHVYM0poYVhObFgyUnBjM0IxZEdWZmNtOTFkR1ZBTVRRZ2JXRnBibDl5WlhOdmJIWmxYMlJwYzNCMWRHVmZjbTkxZEdWQU1UVWdiV0ZwYmw5eVpXTnNZV2x0WDJGbWRHVnlYMlJwYzNCMWRHVmZkR2x0Wlc5MWRGOXliM1YwWlVBeE5nb0tiV0ZwYmw5aFpuUmxjbDlwWmw5bGJITmxRREUzT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qTXpDaUFnSUNBdkx5QmpiR0Z6Y3lCU2FXUmxSWE5qY205M0tFRlNRelJEYjI1MGNtRmpkQ2s2Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNQW9nSUNBZ2NtVjBkWEp1Q2dwdFlXbHVYM0psWTJ4aGFXMWZZV1owWlhKZlpHbHpjSFYwWlY5MGFXMWxiM1YwWDNKdmRYUmxRREUyT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qSTJNZ29nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0NpQWdJQ0IwZUc0Z1QyNURiMjF3YkdWMGFXOXVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUWdMeThnVDI1RGIyMXdiR1YwYVc5dUlHbHpJRzV2ZENCT2IwOXdDaUFnSUNCMGVHNGdRWEJ3YkdsallYUnBiMjVKUkFvZ0lDQWdZWE56WlhKMElDOHZJR05oYmlCdmJteDVJR05oYkd3Z2QyaGxiaUJ1YjNRZ1kzSmxZWFJwYm1jS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3pNd29nSUNBZ0x5OGdZMnhoYzNNZ1VtbGtaVVZ6WTNKdmR5aEJVa00wUTI5dWRISmhZM1FwT2dvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTXlBdkx5QXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzV6ZEdGMGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9Dd2dNekkrQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTVNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JREVLSUNBZ0lHeGxiZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVrZVc1aGJXbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZytDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpZeUNpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFLSUNBZ0lHTmhiR3h6ZFdJZ2NtVmpiR0ZwYlY5aFpuUmxjbDlrYVhOd2RYUmxYM1JwYldWdmRYUUtJQ0FnSUdsdWRHTmZNQ0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDbTFoYVc1ZmNtVnpiMngyWlY5a2FYTndkWFJsWDNKdmRYUmxRREUxT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qSXpNd29nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0NpQWdJQ0IwZUc0Z1QyNURiMjF3YkdWMGFXOXVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUWdMeThnVDI1RGIyMXdiR1YwYVc5dUlHbHpJRzV2ZENCT2IwOXdDaUFnSUNCMGVHNGdRWEJ3YkdsallYUnBiMjVKUkFvZ0lDQWdZWE56WlhKMElDOHZJR05oYmlCdmJteDVJR05oYkd3Z2QyaGxiaUJ1YjNRZ1kzSmxZWFJwYm1jS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3pNd29nSUNBZ0x5OGdZMnhoYzNNZ1VtbGtaVVZ6WTNKdmR5aEJVa00wUTI5dWRISmhZM1FwT2dvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTXlBdkx5QXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzV6ZEdGMGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9Dd2dNekkrQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTVNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JREVLSUNBZ0lHeGxiZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVrZVc1aGJXbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZytDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXpDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHdJQzh2SURFS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdVltOXZiQW9nSUNBZ2FXNTBZMTh4SUM4dklEQUtJQ0FnSUdkbGRHSnBkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJek13b2dJQ0FnTHk4Z1FHRnlZelF1WVdKcGJXVjBhRzlrQ2lBZ0lDQmpZV3hzYzNWaUlISmxjMjlzZG1WZlpHbHpjSFYwWlFvZ0lDQWdhVzUwWTE4d0lDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS2JXRnBibDl5WVdselpWOWthWE53ZFhSbFgzSnZkWFJsUURFME9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakl3TlFvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtDaUFnSUNCMGVHNGdUMjVEYjIxd2JHVjBhVzl1Q2lBZ0lDQWhDaUFnSUNCaGMzTmxjblFnTHk4Z1QyNURiMjF3YkdWMGFXOXVJR2x6SUc1dmRDQk9iMDl3Q2lBZ0lDQjBlRzRnUVhCd2JHbGpZWFJwYjI1SlJBb2dJQ0FnWVhOelpYSjBJQzh2SUdOaGJpQnZibXg1SUdOaGJHd2dkMmhsYmlCdWIzUWdZM0psWVhScGJtY0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG96TXdvZ0lDQWdMeThnWTJ4aGMzTWdVbWxrWlVWelkzSnZkeWhCVWtNMFEyOXVkSEpoWTNRcE9nb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk15QXZMeUF6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeUNpQWdJQ0JrZFhBS0lDQWdJR2x1ZEdOZk1TQXZMeUF3Q2lBZ0lDQmxlSFJ5WVdOMFgzVnBiblF4TmlBdkx5QnZiaUJsY25KdmNqb2dhVzUyWVd4cFpDQmhjbkpoZVNCc1pXNW5kR2dnYUdWaFpHVnlDaUFnSUNCcGJuUmpYeklnTHk4Z01nb2dJQ0FnS3dvZ0lDQWdaR2xuSURFS0lDQWdJR3hsYmdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1a2VXNWhiV2xqWDJGeWNtRjVQR0Z5WXpRdWRXbHVkRGcrQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1qQTFDaUFnSUNBdkx5QkFZWEpqTkM1aFltbHRaWFJvYjJRS0lDQWdJR05oYkd4emRXSWdjbUZwYzJWZlpHbHpjSFYwWlFvZ0lDQWdhVzUwWTE4d0lDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS2JXRnBibDlqYkdGcGJWOWhablJsY2w5MGFXMWxiM1YwWDNKdmRYUmxRREV6T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qRTRNZ29nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0NpQWdJQ0IwZUc0Z1QyNURiMjF3YkdWMGFXOXVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUWdMeThnVDI1RGIyMXdiR1YwYVc5dUlHbHpJRzV2ZENCT2IwOXdDaUFnSUNCMGVHNGdRWEJ3YkdsallYUnBiMjVKUkFvZ0lDQWdZWE56WlhKMElDOHZJR05oYmlCdmJteDVJR05oYkd3Z2QyaGxiaUJ1YjNRZ1kzSmxZWFJwYm1jS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3pNd29nSUNBZ0x5OGdZMnhoYzNNZ1VtbGtaVVZ6WTNKdmR5aEJVa00wUTI5dWRISmhZM1FwT2dvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTXlBdkx5QXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzV6ZEdGMGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9Dd2dNekkrQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTVNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JREVLSUNBZ0lHeGxiZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVrZVc1aGJXbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZytDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRneUNpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFLSUNBZ0lHTmhiR3h6ZFdJZ1kyeGhhVzFmWVdaMFpYSmZkR2x0Wlc5MWRBb2dJQ0FnYVc1MFkxOHdJQzh2SURFS0lDQWdJSEpsZEhWeWJnb0tiV0ZwYmw5amIyNW1hWEp0WDJOdmJYQnNaWFJsWDNKdmRYUmxRREV5T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qRTFPUW9nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0NpQWdJQ0IwZUc0Z1QyNURiMjF3YkdWMGFXOXVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUWdMeThnVDI1RGIyMXdiR1YwYVc5dUlHbHpJRzV2ZENCT2IwOXdDaUFnSUNCMGVHNGdRWEJ3YkdsallYUnBiMjVKUkFvZ0lDQWdZWE56WlhKMElDOHZJR05oYmlCdmJteDVJR05oYkd3Z2QyaGxiaUJ1YjNRZ1kzSmxZWFJwYm1jS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3pNd29nSUNBZ0x5OGdZMnhoYzNNZ1VtbGtaVVZ6WTNKdmR5aEJVa00wUTI5dWRISmhZM1FwT2dvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTXlBdkx5QXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzV6ZEdGMGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9Dd2dNekkrQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTVNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JREVLSUNBZ0lHeGxiZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVrZVc1aGJXbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZytDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRVNUNpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFLSUNBZ0lHTmhiR3h6ZFdJZ1kyOXVabWx5YlY5amIyMXdiR1YwWlFvZ0lDQWdhVzUwWTE4d0lDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS2JXRnBibDl0WVhKclgyUnliM0J2Wm1aZmNtOTFkR1ZBTVRFNkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNVFF3Q2lBZ0lDQXZMeUJBWVhKak5DNWhZbWx0WlhSb2IyUUtJQ0FnSUhSNGJpQlBia052YlhCc1pYUnBiMjRLSUNBZ0lDRUtJQ0FnSUdGemMyVnlkQ0F2THlCUGJrTnZiWEJzWlhScGIyNGdhWE1nYm05MElFNXZUM0FLSUNBZ0lIUjRiaUJCY0hCc2FXTmhkR2x2YmtsRUNpQWdJQ0JoYzNObGNuUWdMeThnWTJGdUlHOXViSGtnWTJGc2JDQjNhR1Z1SUc1dmRDQmpjbVZoZEdsdVp3b2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPak16Q2lBZ0lDQXZMeUJqYkdGemN5QlNhV1JsUlhOamNtOTNLRUZTUXpSRGIyNTBjbUZqZENrNkNpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeENpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdhVzUwWTE4eklDOHZJRE15Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5OMFlYUnBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRMQ0F6TWo0S0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURJS0lDQWdJR1IxY0FvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHVjRkSEpoWTNSZmRXbHVkREUySUM4dklHOXVJR1Z5Y205eU9pQnBiblpoYkdsa0lHRnljbUY1SUd4bGJtZDBhQ0JvWldGa1pYSUtJQ0FnSUdsdWRHTmZNaUF2THlBeUNpQWdJQ0FyQ2lBZ0lDQmthV2NnTVFvZ0lDQWdiR1Z1Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG1SNWJtRnRhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPRDRLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveE5EQUtJQ0FnSUM4dklFQmhjbU0wTG1GaWFXMWxkR2h2WkFvZ0lDQWdZMkZzYkhOMVlpQnRZWEpyWDJSeWIzQnZabVlLSUNBZ0lHbHVkR05mTUNBdkx5QXhDaUFnSUNCeVpYUjFjbTRLQ20xaGFXNWZjM1JoY25SZmNtbGtaVjl5YjNWMFpVQXhNRG9LSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveE1qRUtJQ0FnSUM4dklFQmhjbU0wTG1GaWFXMWxkR2h2WkFvZ0lDQWdkSGh1SUU5dVEyOXRjR3hsZEdsdmJnb2dJQ0FnSVFvZ0lDQWdZWE56WlhKMElDOHZJRTl1UTI5dGNHeGxkR2x2YmlCcGN5QnViM1FnVG05UGNBb2dJQ0FnZEhodUlFRndjR3hwWTJGMGFXOXVTVVFLSUNBZ0lHRnpjMlZ5ZENBdkx5QmpZVzRnYjI1c2VTQmpZV3hzSUhkb1pXNGdibTkwSUdOeVpXRjBhVzVuQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk16TUtJQ0FnSUM4dklHTnNZWE56SUZKcFpHVkZjMk55YjNjb1FWSkRORU52Ym5SeVlXTjBLVG9LSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREVLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCcGJuUmpYek1nTHk4Z016SUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVjM1JoZEdsalgyRnljbUY1UEdGeVl6UXVkV2x1ZERnc0lETXlQZ29nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNZ29nSUNBZ1pIVndDaUFnSUNCcGJuUmpYekVnTHk4Z01Bb2dJQ0FnWlhoMGNtRmpkRjkxYVc1ME1UWWdMeThnYjI0Z1pYSnliM0k2SUdsdWRtRnNhV1FnWVhKeVlYa2diR1Z1WjNSb0lHaGxZV1JsY2dvZ0lDQWdhVzUwWTE4eUlDOHZJRElLSUNBZ0lDc0tJQ0FnSUdScFp5QXhDaUFnSUNCc1pXNEtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVaSGx1WVcxcFkxOWhjbkpoZVR4aGNtTTBMblZwYm5RNFBnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakV5TVFvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtDaUFnSUNCallXeHNjM1ZpSUhOMFlYSjBYM0pwWkdVS0lDQWdJR2x1ZEdOZk1DQXZMeUF4Q2lBZ0lDQnlaWFIxY200S0NtMWhhVzVmWTJGdVkyVnNYM1J5YVhCZmNtOTFkR1ZBT1RvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hNREFLSUNBZ0lDOHZJRUJoY21NMExtRmlhVzFsZEdodlpBb2dJQ0FnZEhodUlFOXVRMjl0Y0d4bGRHbHZiZ29nSUNBZ0lRb2dJQ0FnWVhOelpYSjBJQzh2SUU5dVEyOXRjR3hsZEdsdmJpQnBjeUJ1YjNRZ1RtOVBjQW9nSUNBZ2RIaHVJRUZ3Y0d4cFkyRjBhVzl1U1VRS0lDQWdJR0Z6YzJWeWRDQXZMeUJqWVc0Z2IyNXNlU0JqWVd4c0lIZG9aVzRnYm05MElHTnlaV0YwYVc1bkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNek1LSUNBZ0lDOHZJR05zWVhOeklGSnBaR1ZGYzJOeWIzY29RVkpETkVOdmJuUnlZV04wS1RvS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURFS0lDQWdJR1IxY0FvZ0lDQWdiR1Z1Q2lBZ0lDQnBiblJqWHpNZ0x5OGdNeklLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1YzNSaGRHbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZ3NJRE15UGdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTWdvZ0lDQWdaSFZ3Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNQW9nSUNBZ1pYaDBjbUZqZEY5MWFXNTBNVFlnTHk4Z2IyNGdaWEp5YjNJNklHbHVkbUZzYVdRZ1lYSnlZWGtnYkdWdVozUm9JR2hsWVdSbGNnb2dJQ0FnYVc1MFkxOHlJQzh2SURJS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQnNaVzRLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pFd01Bb2dJQ0FnTHk4Z1FHRnlZelF1WVdKcGJXVjBhRzlrQ2lBZ0lDQmpZV3hzYzNWaUlHTmhibU5sYkY5MGNtbHdDaUFnSUNCcGJuUmpYekFnTHk4Z01Rb2dJQ0FnY21WMGRYSnVDZ3B0WVdsdVgySnZiMnRmZEhKcGNGOXliM1YwWlVBNE9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPalkxQ2lBZ0lDQXZMeUJBWVhKak5DNWhZbWx0WlhSb2IyUUtJQ0FnSUhSNGJpQlBia052YlhCc1pYUnBiMjRLSUNBZ0lDRUtJQ0FnSUdGemMyVnlkQ0F2THlCUGJrTnZiWEJzWlhScGIyNGdhWE1nYm05MElFNXZUM0FLSUNBZ0lIUjRiaUJCY0hCc2FXTmhkR2x2YmtsRUNpQWdJQ0JoYzNObGNuUWdMeThnWTJGdUlHOXViSGtnWTJGc2JDQjNhR1Z1SUc1dmRDQmpjbVZoZEdsdVp3b2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPak16Q2lBZ0lDQXZMeUJqYkdGemN5QlNhV1JsUlhOamNtOTNLRUZTUXpSRGIyNTBjbUZqZENrNkNpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeENpQWdJQ0JrZFhBS0lDQWdJR2x1ZEdOZk1TQXZMeUF3Q2lBZ0lDQmxlSFJ5WVdOMFgzVnBiblF4TmlBdkx5QnZiaUJsY25KdmNqb2dhVzUyWVd4cFpDQmhjbkpoZVNCc1pXNW5kR2dnYUdWaFpHVnlDaUFnSUNCcGJuUmpYeklnTHk4Z01nb2dJQ0FnS3dvZ0lDQWdaR2xuSURFS0lDQWdJR3hsYmdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1a2VXNWhiV2xqWDJGeWNtRjVQR0Z5WXpRdWRXbHVkRGcrQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2FXNTBZMTh6SUM4dklETXlDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMbk4wWVhScFkxOWhjbkpoZVR4aGNtTTBMblZwYm5RNExDQXpNajRLSUNBZ0lIUjRiaUJIY205MWNFbHVaR1Y0Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNUW9nSUNBZ0xRb2dJQ0FnWkhWd0NpQWdJQ0JuZEhodWN5QlVlWEJsUlc1MWJRb2dJQ0FnYVc1MFkxOHdJQzh2SUhCaGVRb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUIwY21GdWMyRmpkR2x2YmlCMGVYQmxJR2x6SUhCaGVRb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPalkxQ2lBZ0lDQXZMeUJBWVhKak5DNWhZbWx0WlhSb2IyUUtJQ0FnSUdOaGJHeHpkV0lnWW05dmExOTBjbWx3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dwdFlXbHVYMmRsZEY5eWFXUmxYM0p2ZFhSbFFEYzZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TlRrS0lDQWdJQzh2SUVCaGNtTTBMbUZpYVcxbGRHaHZaQ2h5WldGa2IyNXNlVDFVY25WbEtRb2dJQ0FnZEhodUlFOXVRMjl0Y0d4bGRHbHZiZ29nSUNBZ0lRb2dJQ0FnWVhOelpYSjBJQzh2SUU5dVEyOXRjR3hsZEdsdmJpQnBjeUJ1YjNRZ1RtOVBjQW9nSUNBZ2RIaHVJRUZ3Y0d4cFkyRjBhVzl1U1VRS0lDQWdJR0Z6YzJWeWRDQXZMeUJqWVc0Z2IyNXNlU0JqWVd4c0lIZG9aVzRnYm05MElHTnlaV0YwYVc1bkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNek1LSUNBZ0lDOHZJR05zWVhOeklGSnBaR1ZGYzJOeWIzY29RVkpETkVOdmJuUnlZV04wS1RvS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURFS0lDQWdJR1IxY0FvZ0lDQWdiR1Z1Q2lBZ0lDQnBiblJqWHpNZ0x5OGdNeklLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1YzNSaGRHbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZ3NJRE15UGdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTWdvZ0lDQWdaSFZ3Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNQW9nSUNBZ1pYaDBjbUZqZEY5MWFXNTBNVFlnTHk4Z2IyNGdaWEp5YjNJNklHbHVkbUZzYVdRZ1lYSnlZWGtnYkdWdVozUm9JR2hsWVdSbGNnb2dJQ0FnYVc1MFkxOHlJQzh2SURJS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQnNaVzRLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1WkhsdVlXMXBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRQZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pVNUNpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFvY21WaFpHOXViSGs5VkhKMVpTa0tJQ0FnSUdOaGJHeHpkV0lnWjJWMFgzSnBaR1VLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlREUxTVdZM1l6YzFDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lHeHZad29nSUNBZ2FXNTBZMTh3SUM4dklERUtJQ0FnSUhKbGRIVnliZ29LYldGcGJsOXpaWFJmWVdSdGFXNWZjbTkxZEdWQU5qb0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG8xTXdvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtDaUFnSUNCMGVHNGdUMjVEYjIxd2JHVjBhVzl1Q2lBZ0lDQWhDaUFnSUNCaGMzTmxjblFnTHk4Z1QyNURiMjF3YkdWMGFXOXVJR2x6SUc1dmRDQk9iMDl3Q2lBZ0lDQjBlRzRnUVhCd2JHbGpZWFJwYjI1SlJBb2dJQ0FnWVhOelpYSjBJQzh2SUdOaGJpQnZibXg1SUdOaGJHd2dkMmhsYmlCdWIzUWdZM0psWVhScGJtY0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG96TXdvZ0lDQWdMeThnWTJ4aGMzTWdVbWxrWlVWelkzSnZkeWhCVWtNMFEyOXVkSEpoWTNRcE9nb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1DQXZMeUF4Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5WcGJuUTRDaUFnSUNCaWRHOXBDaUFnSUNCMGVHNWhjeUJCWTJOdmRXNTBjd29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pVekNpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFLSUNBZ0lHTmhiR3h6ZFdJZ2MyVjBYMkZrYldsdUNpQWdJQ0JwYm5Salh6QWdMeThnTVFvZ0lDQWdjbVYwZFhKdUNncHRZV2x1WDJOeVpXRjBaVjl5YjNWMFpVQTFPZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pRMENpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFvWTNKbFlYUmxQU0p5WlhGMWFYSmxJaWtLSUNBZ0lIUjRiaUJQYmtOdmJYQnNaWFJwYjI0S0lDQWdJQ0VLSUNBZ0lHRnpjMlZ5ZENBdkx5QlBia052YlhCc1pYUnBiMjRnYVhNZ2JtOTBJRTV2VDNBS0lDQWdJSFI0YmlCQmNIQnNhV05oZEdsdmJrbEVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUWdMeThnWTJGdUlHOXViSGtnWTJGc2JDQjNhR1Z1SUdOeVpXRjBhVzVuQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk16TUtJQ0FnSUM4dklHTnNZWE56SUZKcFpHVkZjMk55YjNjb1FWSkRORU52Ym5SeVlXTjBLVG9LSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREVLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCd2RYTm9hVzUwSURnZ0x5OGdPQW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzUxYVc1ME5qUUtJQ0FnSUdKMGIya0tJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklESUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0J3ZFhOb2FXNTBJRGdnTHk4Z09Bb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNTFhVzUwTmpRS0lDQWdJR0owYjJrS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUbzBOQW9nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0tHTnlaV0YwWlQwaWNtVnhkV2x5WlNJcENpQWdJQ0JqWVd4c2MzVmlJR055WldGMFpRb2dJQ0FnYVc1MFkxOHdJQzh2SURFS0lDQWdJSEpsZEhWeWJnb0tDaTh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTV5YVdSbFgyVnpZM0p2ZHk1amIyNTBjbUZqZEM1U2FXUmxSWE5qY205M0xtTnlaV0YwWlNoMGFXMWxiM1YwWDNKdmRXNWtjem9nZFdsdWREWTBMQ0JrYVhOd2RYUmxYM1JwYldWdmRYUmZjbTkxYm1Sek9pQjFhVzUwTmpRcElDMCtJSFp2YVdRNkNtTnlaV0YwWlRvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUbzBOQzAwTlFvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtLR055WldGMFpUMGljbVZ4ZFdseVpTSXBDaUFnSUNBdkx5QmtaV1lnWTNKbFlYUmxLSE5sYkdZc0lIUnBiV1Z2ZFhSZmNtOTFibVJ6T2lCVlNXNTBOalFzSUdScGMzQjFkR1ZmZEdsdFpXOTFkRjl5YjNWdVpITTZJRlZKYm5RMk5Da2dMVDRnVG05dVpUb0tJQ0FnSUhCeWIzUnZJRElnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qUTJDaUFnSUNBdkx5QmhjM05sY25RZ2RHbHRaVzkxZEY5eWIzVnVaSE1nUGlCVlNXNTBOalFvTUNrc0lDSlVhVzFsYjNWMElISnZkVzVrY3lCdGRYTjBJR0psSUdkeVpXRjBaWElnZEdoaGJpQXdJZ29nSUNBZ1puSmhiV1ZmWkdsbklDMHlDaUFnSUNCaGMzTmxjblFnTHk4Z1ZHbHRaVzkxZENCeWIzVnVaSE1nYlhWemRDQmlaU0JuY21WaGRHVnlJSFJvWVc0Z01Bb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPalEzQ2lBZ0lDQXZMeUJoYzNObGNuUWdaR2x6Y0hWMFpWOTBhVzFsYjNWMFgzSnZkVzVrY3lBK0lGVkpiblEyTkNnd0tTd2dJa1JwYzNCMWRHVWdkR2x0Wlc5MWRDQnliM1Z1WkhNZ2JYVnpkQ0JpWlNCbmNtVmhkR1Z5SUhSb1lXNGdNQ0lLSUNBZ0lHWnlZVzFsWDJScFp5QXRNUW9nSUNBZ1lYTnpaWEowSUM4dklFUnBjM0IxZEdVZ2RHbHRaVzkxZENCeWIzVnVaSE1nYlhWemRDQmlaU0JuY21WaGRHVnlJSFJvWVc0Z01Bb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPalE1Q2lBZ0lDQXZMeUJ6Wld4bUxtRmtiV2x1SUQwZ1IyeHZZbUZzTG1OeVpXRjBiM0pmWVdSa2NtVnpjd29nSUNBZ1lubDBaV05mTVNBdkx5QWlZV1J0YVc0aUNpQWdJQ0JuYkc5aVlXd2dRM0psWVhSdmNrRmtaSEpsYzNNS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZOVEFLSUNBZ0lDOHZJSE5sYkdZdWRHbHRaVzkxZEY5eWIzVnVaSE1nUFNCMGFXMWxiM1YwWDNKdmRXNWtjd29nSUNBZ1lubDBaV05mTWlBdkx5QWlkR2x0Wlc5MWRGOXliM1Z1WkhNaUNpQWdJQ0JtY21GdFpWOWthV2NnTFRJS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZOVEVLSUNBZ0lDOHZJSE5sYkdZdVpHbHpjSFYwWlY5MGFXMWxiM1YwWDNKdmRXNWtjeUE5SUdScGMzQjFkR1ZmZEdsdFpXOTFkRjl5YjNWdVpITUtJQ0FnSUdKNWRHVmpYek1nTHk4Z0ltUnBjM0IxZEdWZmRHbHRaVzkxZEY5eWIzVnVaSE1pQ2lBZ0lDQm1jbUZ0WlY5a2FXY2dMVEVLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQnlaWFJ6ZFdJS0Nnb3ZMeUJ6YldGeWRGOWpiMjUwY21GamRITXVjbWxrWlY5bGMyTnliM2N1WTI5dWRISmhZM1F1VW1sa1pVVnpZM0p2ZHk1elpYUmZZV1J0YVc0b2JtVjNYMkZrYldsdU9pQmllWFJsY3lrZ0xUNGdkbTlwWkRvS2MyVjBYMkZrYldsdU9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPalV6TFRVMENpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFLSUNBZ0lDOHZJR1JsWmlCelpYUmZZV1J0YVc0b2MyVnNaaXdnYm1WM1gyRmtiV2x1T2lCQlkyTnZkVzUwS1NBdFBpQk9iMjVsT2dvZ0lDQWdjSEp2ZEc4Z01TQXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TlRVS0lDQWdJQzh2SUdGemMyVnlkQ0JVZUc0dWMyVnVaR1Z5SUQwOUlFZHNiMkpoYkM1amNtVmhkRzl5WDJGa1pISmxjM01zSUNKUGJteDVJR055WldGMGIzSWdZMkZ1SUhObGRDQmhaRzFwYmlJS0lDQWdJSFI0YmlCVFpXNWtaWElLSUNBZ0lHZHNiMkpoYkNCRGNtVmhkRzl5UVdSa2NtVnpjd29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCUGJteDVJR055WldGMGIzSWdZMkZ1SUhObGRDQmhaRzFwYmdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qVTJDaUFnSUNBdkx5QmhjM05sY25RZ2JtVjNYMkZrYldsdUlDRTlJRWRzYjJKaGJDNTZaWEp2WDJGa1pISmxjM01zSUNKQlpHMXBiaUJqWVc1dWIzUWdZbVVnZW1WeWJ5QmhaR1J5WlhOeklnb2dJQ0FnWm5KaGJXVmZaR2xuSUMweENpQWdJQ0JuYkc5aVlXd2dXbVZ5YjBGa1pISmxjM01LSUNBZ0lDRTlDaUFnSUNCaGMzTmxjblFnTHk4Z1FXUnRhVzRnWTJGdWJtOTBJR0psSUhwbGNtOGdZV1JrY21WemN3b2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPalUzQ2lBZ0lDQXZMeUJ6Wld4bUxtRmtiV2x1SUQwZ2JtVjNYMkZrYldsdUNpQWdJQ0JpZVhSbFkxOHhJQzh2SUNKaFpHMXBiaUlLSUNBZ0lHWnlZVzFsWDJScFp5QXRNUW9nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lISmxkSE4xWWdvS0NpOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5NXlhV1JsWDJWelkzSnZkeTVqYjI1MGNtRmpkQzVTYVdSbFJYTmpjbTkzTG1kbGRGOXlhV1JsS0hKcFpHVnlPaUJpZVhSbGN5d2djbWxrWlY5cFpEb2dZbmwwWlhNcElDMCtJR0o1ZEdWek9ncG5aWFJmY21sa1pUb0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG8xT1MwMk1Bb2dJQ0FnTHk4Z1FHRnlZelF1WVdKcGJXVjBhRzlrS0hKbFlXUnZibXg1UFZSeWRXVXBDaUFnSUNBdkx5QmtaV1lnWjJWMFgzSnBaR1VvYzJWc1ppd2djbWxrWlhJNklHRnlZelF1UVdSa2NtVnpjeXdnY21sa1pWOXBaRG9nWVhKak5DNVRkSEpwYm1jcElDMCtJRkpwWkdWVGRHRjBaVG9LSUNBZ0lIQnliM1J2SURJZ01Rb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPall4Q2lBZ0lDQXZMeUJyWlhrZ1BTQnZjQzV6YUdFeU5UWW9jbWxrWlhJdVlubDBaWE1nS3lCeWFXUmxYMmxrTG1KNWRHVnpLUW9nSUNBZ1puSmhiV1ZmWkdsbklDMHlDaUFnSUNCbWNtRnRaVjlrYVdjZ0xURUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ2MyaGhNalUyQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk5qSUtJQ0FnSUM4dklHRnpjMlZ5ZENCclpYa2dhVzRnYzJWc1ppNXlhV1JsY3l3Z0lsSnBaR1VnWkc5bGN5QnViM1FnWlhocGMzUWlDaUFnSUNCa2RYQUtJQ0FnSUdKdmVGOXNaVzRLSUNBZ0lHSjFjbmtnTVFvZ0lDQWdZWE56WlhKMElDOHZJRkpwWkdVZ1pHOWxjeUJ1YjNRZ1pYaHBjM1FLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRvMk13b2dJQ0FnTHk4Z2NtVjBkWEp1SUhObGJHWXVjbWxrWlhOYmEyVjVYUzVqYjNCNUtDa0tJQ0FnSUdKdmVGOW5aWFFLSUNBZ0lHRnpjMlZ5ZENBdkx5QmphR1ZqYXlCelpXeG1MbkpwWkdWeklHVnVkSEo1SUdWNGFYTjBjd29nSUNBZ2NtVjBjM1ZpQ2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekxuSnBaR1ZmWlhOamNtOTNMbU52Ym5SeVlXTjBMbEpwWkdWRmMyTnliM2N1WW05dmExOTBjbWx3S0hKcFpHVmZhV1E2SUdKNWRHVnpMQ0JrY21sMlpYSTZJR0o1ZEdWekxDQndZWGs2SUhWcGJuUTJOQ2tnTFQ0Z2RtOXBaRG9LWW05dmExOTBjbWx3T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qWTFMVGN4Q2lBZ0lDQXZMeUJBWVhKak5DNWhZbWx0WlhSb2IyUUtJQ0FnSUM4dklHUmxaaUJpYjI5clgzUnlhWEFvQ2lBZ0lDQXZMeUFnSUNBZ2MyVnNaaXdLSUNBZ0lDOHZJQ0FnSUNCeWFXUmxYMmxrT2lCaGNtTTBMbE4wY21sdVp5d0tJQ0FnSUM4dklDQWdJQ0JrY21sMlpYSTZJR0Z5WXpRdVFXUmtjbVZ6Y3l3S0lDQWdJQzh2SUNBZ0lDQndZWGs2SUdkMGVHNHVVR0Y1YldWdWRGUnlZVzV6WVdOMGFXOXVMQW9nSUNBZ0x5OGdLU0F0UGlCT2IyNWxPZ29nSUNBZ2NISnZkRzhnTXlBd0NpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZOeklLSUNBZ0lDOHZJSEpwWkdWeUlEMGdZWEpqTkM1QlpHUnlaWE56S0ZSNGJpNXpaVzVrWlhJcENpQWdJQ0IwZUc0Z1UyVnVaR1Z5Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk56TUtJQ0FnSUM4dklHdGxlU0E5SUc5d0xuTm9ZVEkxTmloeWFXUmxjaTVpZVhSbGN5QXJJSEpwWkdWZmFXUXVZbmwwWlhNcENpQWdJQ0JrZFhBS0lDQWdJR1p5WVcxbFgyUnBaeUF0TXdvZ0lDQWdZMjl1WTJGMENpQWdJQ0J6YUdFeU5UWUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG8zTlFvZ0lDQWdMeThnWVhOelpYSjBJR3RsZVNCdWIzUWdhVzRnYzJWc1ppNXlhV1JsY3l3Z0lsSnBaR1VnWVd4eVpXRmtlU0JsZUdsemRITWlDaUFnSUNCa2RYQUtJQ0FnSUdKdmVGOXNaVzRLSUNBZ0lHSjFjbmtnTVFvZ0lDQWdJUW9nSUNBZ1lYTnpaWEowSUM4dklGSnBaR1VnWVd4eVpXRmtlU0JsZUdsemRITUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG8zTndvZ0lDQWdMeThnY0dGNUxtZHliM1Z3WDJsdVpHVjRJQ3NnVlVsdWREWTBLREVwSUQwOUlGUjRiaTVuY205MWNGOXBibVJsZUFvZ0lDQWdabkpoYldWZlpHbG5JQzB4Q2lBZ0lDQm5kSGh1Y3lCSGNtOTFjRWx1WkdWNENpQWdJQ0JwYm5Salh6QWdMeThnTVFvZ0lDQWdLd29nSUNBZ2RIaHVJRWR5YjNWd1NXNWtaWGdLSUNBZ0lEMDlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TnpZdE56Z0tJQ0FnSUM4dklHRnpjMlZ5ZENBb0NpQWdJQ0F2THlBZ0lDQWdjR0Y1TG1keWIzVndYMmx1WkdWNElDc2dWVWx1ZERZMEtERXBJRDA5SUZSNGJpNW5jbTkxY0Y5cGJtUmxlQW9nSUNBZ0x5OGdLU3dnSWxCaGVXMWxiblFnZEhKaGJuTmhZM1JwYjI0Z2JYVnpkQ0JwYlcxbFpHbGhkR1ZzZVNCd2NtVmpaV1JsSUdGd2NHeHBZMkYwYVc5dUlHTmhiR3dpQ2lBZ0lDQmhjM05sY25RZ0x5OGdVR0Y1YldWdWRDQjBjbUZ1YzJGamRHbHZiaUJ0ZFhOMElHbHRiV1ZrYVdGMFpXeDVJSEJ5WldObFpHVWdZWEJ3YkdsallYUnBiMjRnWTJGc2JBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPamM1Q2lBZ0lDQXZMeUJoYzNObGNuUWdjR0Y1TG5KbFkyVnBkbVZ5SUQwOUlFZHNiMkpoYkM1amRYSnlaVzUwWDJGd2NHeHBZMkYwYVc5dVgyRmtaSEpsYzNNc0lDSlFZWGx0Wlc1MElISmxZMlZwZG1WeUlHMTFjM1FnWW1VZ1lYQndJR0ZrWkhKbGMzTWlDaUFnSUNCbWNtRnRaVjlrYVdjZ0xURUtJQ0FnSUdkMGVHNXpJRkpsWTJWcGRtVnlDaUFnSUNCbmJHOWlZV3dnUTNWeWNtVnVkRUZ3Y0d4cFkyRjBhVzl1UVdSa2NtVnpjd29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCUVlYbHRaVzUwSUhKbFkyVnBkbVZ5SUcxMWMzUWdZbVVnWVhCd0lHRmtaSEpsYzNNS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUbzRNQW9nSUNBZ0x5OGdZWE56WlhKMElIQmhlUzV6Wlc1a1pYSWdQVDBnVkhodUxuTmxibVJsY2l3Z0lsQmhlVzFsYm5RZ2MyVnVaR1Z5SUcxMWMzUWdZbVVnZEhKaGJuTmhZM1JwYjI0Z2MyVnVaR1Z5SWdvZ0lDQWdabkpoYldWZlpHbG5JQzB4Q2lBZ0lDQm5kSGh1Y3lCVFpXNWtaWElLSUNBZ0lIUjRiaUJUWlc1a1pYSUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnVUdGNWJXVnVkQ0J6Wlc1a1pYSWdiWFZ6ZENCaVpTQjBjbUZ1YzJGamRHbHZiaUJ6Wlc1a1pYSUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG80TVFvZ0lDQWdMeThnWVhOelpYSjBJSEJoZVM1amJHOXpaVjl5WlcxaGFXNWtaWEpmZEc4Z1BUMGdSMnh2WW1Gc0xucGxjbTlmWVdSa2NtVnpjeXdnSWxCaGVXMWxiblFnWTJ4dmMyVmZjbVZ0WVdsdVpHVnlYM1J2SUcxMWMzUWdZbVVnZW1WeWJ5QmhaR1J5WlhOeklnb2dJQ0FnWm5KaGJXVmZaR2xuSUMweENpQWdJQ0JuZEhodWN5QkRiRzl6WlZKbGJXRnBibVJsY2xSdkNpQWdJQ0JuYkc5aVlXd2dXbVZ5YjBGa1pISmxjM01LSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z1VHRjViV1Z1ZENCamJHOXpaVjl5WlcxaGFXNWtaWEpmZEc4Z2JYVnpkQ0JpWlNCNlpYSnZJR0ZrWkhKbGMzTUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG80TWdvZ0lDQWdMeThnWVhOelpYSjBJSEJoZVM1eVpXdGxlVjkwYnlBOVBTQkhiRzlpWVd3dWVtVnliMTloWkdSeVpYTnpMQ0FpVUdGNWJXVnVkQ0J5Wld0bGVWOTBieUJ0ZFhOMElHSmxJSHBsY204Z1lXUmtjbVZ6Y3lJS0lDQWdJR1p5WVcxbFgyUnBaeUF0TVFvZ0lDQWdaM1I0Ym5NZ1VtVnJaWGxVYndvZ0lDQWdaMnh2WW1Gc0lGcGxjbTlCWkdSeVpYTnpDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUZCaGVXMWxiblFnY21WclpYbGZkRzhnYlhWemRDQmlaU0I2WlhKdklHRmtaSEpsYzNNS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUbzRNd29nSUNBZ0x5OGdZWE56WlhKMElGUjRiaTV5Wld0bGVWOTBieUE5UFNCSGJHOWlZV3d1ZW1WeWIxOWhaR1J5WlhOekxDQWlWSEpoYm5OaFkzUnBiMjRnY21WclpYbGZkRzhnYlhWemRDQmlaU0I2WlhKdklHRmtaSEpsYzNNaUNpQWdJQ0IwZUc0Z1VtVnJaWGxVYndvZ0lDQWdaMnh2WW1Gc0lGcGxjbTlCWkdSeVpYTnpDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUZSeVlXNXpZV04wYVc5dUlISmxhMlY1WDNSdklHMTFjM1FnWW1VZ2VtVnlieUJoWkdSeVpYTnpDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2T0RRS0lDQWdJQzh2SUdGemMyVnlkQ0J3WVhrdVlXMXZkVzUwSUQ0OUlGVkpiblEyTkNoTlNVNWZSa0ZTUlNBcklFSlBXRjlOUWxJcExDQWlVR0Y1YldWdWRDQmhiVzkxYm5RZ1ltVnNiM2NnYldsdWFXMTFiU0JtWVhKbElDc2dUVUpTSWdvZ0lDQWdabkpoYldWZlpHbG5JQzB4Q2lBZ0lDQm5kSGh1Y3lCQmJXOTFiblFLSUNBZ0lHUjFjQW9nSUNBZ2NIVnphR2x1ZENBeE5EYzNNREFnTHk4Z01UUTNOekF3Q2lBZ0lDQStQUW9nSUNBZ1lYTnpaWEowSUM4dklGQmhlVzFsYm5RZ1lXMXZkVzUwSUdKbGJHOTNJRzFwYm1sdGRXMGdabUZ5WlNBcklFMUNVZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pnMUNpQWdJQ0F2THlCaGMzTmxjblFnWkhKcGRtVnlMbTVoZEdsMlpTQWhQU0JVZUc0dWMyVnVaR1Z5TENBaVJISnBkbVZ5SUdOaGJtNXZkQ0JpWlNCeWFXUmxjaUlLSUNBZ0lHWnlZVzFsWDJScFp5QXRNZ29nSUNBZ2RIaHVJRk5sYm1SbGNnb2dJQ0FnSVQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJFY21sMlpYSWdZMkZ1Ym05MElHSmxJSEpwWkdWeUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZPRGNLSUNBZ0lDOHZJR1poY21VZ1BTQndZWGt1WVcxdmRXNTBJQzBnVlVsdWREWTBLRUpQV0Y5TlFsSXBDaUFnSUNCcGJuUmpJRFFnTHk4Z05EYzNNREFLSUNBZ0lDMEtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG80T0FvZ0lDQWdMeThnWm1GeVpWOWhjbU0wSUQwZ1lYSmpOQzVWU1c1ME5qUW9abUZ5WlNrS0lDQWdJR2wwYjJJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUbzVNQzA1TmdvZ0lDQWdMeThnYzJWc1ppNXlhV1JsYzF0clpYbGRJRDBnVW1sa1pWTjBZWFJsS0FvZ0lDQWdMeThnSUNBZ0lISnBaR1Z5UFhKcFpHVnlMQW9nSUNBZ0x5OGdJQ0FnSUdSeWFYWmxjajFrY21sMlpYSXNDaUFnSUNBdkx5QWdJQ0FnWVcxdmRXNTBQV1poY21WZllYSmpOQ3dLSUNBZ0lDOHZJQ0FnSUNCemRHRjBkWE05WVhKak5DNVZTVzUwT0NoVFZFRlVWVk5mUWs5UFMwVkVLU3dLSUNBZ0lDOHZJQ0FnSUNCeWIzVnVaRDFoY21NMExsVkpiblEyTkNnd0tTd0tJQ0FnSUM4dklDa0tJQ0FnSUdScFp5QXlDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUSUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ1pHbG5JREVLSUNBZ0lHTnZibU5oZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qazBDaUFnSUNBdkx5QnpkR0YwZFhNOVlYSmpOQzVWU1c1ME9DaFRWRUZVVlZOZlFrOVBTMFZFS1N3S0lDQWdJSEIxYzJoaWVYUmxjeUF3ZURBd0NpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZPVEF0T1RZS0lDQWdJQzh2SUhObGJHWXVjbWxrWlhOYmEyVjVYU0E5SUZKcFpHVlRkR0YwWlNnS0lDQWdJQzh2SUNBZ0lDQnlhV1JsY2oxeWFXUmxjaXdLSUNBZ0lDOHZJQ0FnSUNCa2NtbDJaWEk5WkhKcGRtVnlMQW9nSUNBZ0x5OGdJQ0FnSUdGdGIzVnVkRDFtWVhKbFgyRnlZelFzQ2lBZ0lDQXZMeUFnSUNBZ2MzUmhkSFZ6UFdGeVl6UXVWVWx1ZERnb1UxUkJWRlZUWDBKUFQwdEZSQ2tzQ2lBZ0lDQXZMeUFnSUNBZ2NtOTFibVE5WVhKak5DNVZTVzUwTmpRb01Da3NDaUFnSUNBdkx5QXBDaUFnSUNCamIyNWpZWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRvNU5Rb2dJQ0FnTHk4Z2NtOTFibVE5WVhKak5DNVZTVzUwTmpRb01Da3NDaUFnSUNCd2RYTm9ZbmwwWlhNZ01IZ3dNREF3TURBd01EQXdNREF3TURBd0NpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZPVEF0T1RZS0lDQWdJQzh2SUhObGJHWXVjbWxrWlhOYmEyVjVYU0E5SUZKcFpHVlRkR0YwWlNnS0lDQWdJQzh2SUNBZ0lDQnlhV1JsY2oxeWFXUmxjaXdLSUNBZ0lDOHZJQ0FnSUNCa2NtbDJaWEk5WkhKcGRtVnlMQW9nSUNBZ0x5OGdJQ0FnSUdGdGIzVnVkRDFtWVhKbFgyRnlZelFzQ2lBZ0lDQXZMeUFnSUNBZ2MzUmhkSFZ6UFdGeVl6UXVWVWx1ZERnb1UxUkJWRlZUWDBKUFQwdEZSQ2tzQ2lBZ0lDQXZMeUFnSUNBZ2NtOTFibVE5WVhKak5DNVZTVzUwTmpRb01Da3NDaUFnSUNBdkx5QXBDaUFnSUNCamIyNWpZWFFLSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnYzNkaGNBb2dJQ0FnWW05NFgzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2prNENpQWdJQ0F2THlCaGNtTTBMbVZ0YVhRb0lrSnZiMnRsWkNoemRISnBibWNzWVdSa2NtVnpjeXhoWkdSeVpYTnpMSFZwYm5RMk5Da2lMQ0J5YVdSbFgybGtMQ0J5YVdSbGNpd2daSEpwZG1WeUxDQm1ZWEpsWDJGeVl6UXBDaUFnSUNCaWVYUmxZMTh3SUM4dklEQjRNREEwWVFvZ0lDQWdkVzVqYjNabGNpQXlDaUFnSUNCamIyNWpZWFFLSUNBZ0lHWnlZVzFsWDJScFp5QXRNZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR1p5WVcxbFgyUnBaeUF0TXdvZ0lDQWdZMjl1WTJGMENpQWdJQ0J3ZFhOb1lubDBaWE1nTUhoaU1UZGhaV00yTVNBdkx5QnRaWFJvYjJRZ0lrSnZiMnRsWkNoemRISnBibWNzWVdSa2NtVnpjeXhoWkdSeVpYTnpMSFZwYm5RMk5Da2lDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lHeHZad29nSUNBZ2NtVjBjM1ZpQ2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekxuSnBaR1ZmWlhOamNtOTNMbU52Ym5SeVlXTjBMbEpwWkdWRmMyTnliM2N1WTJGdVkyVnNYM1J5YVhBb2NtbGtaWEk2SUdKNWRHVnpMQ0J5YVdSbFgybGtPaUJpZVhSbGN5a2dMVDRnZG05cFpEb0tZMkZ1WTJWc1gzUnlhWEE2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UQXdMVEV3TVFvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtDaUFnSUNBdkx5QmtaV1lnWTJGdVkyVnNYM1J5YVhBb2MyVnNaaXdnY21sa1pYSTZJR0Z5WXpRdVFXUmtjbVZ6Y3l3Z2NtbGtaVjlwWkRvZ1lYSmpOQzVUZEhKcGJtY3BJQzArSUU1dmJtVTZDaUFnSUNCd2NtOTBieUF5SURBS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hNRElLSUNBZ0lDOHZJR3RsZVNBOUlHOXdMbk5vWVRJMU5paHlhV1JsY2k1aWVYUmxjeUFySUhKcFpHVmZhV1F1WW5sMFpYTXBDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUSUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE1Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemFHRXlOVFlLSUNBZ0lHUjFjRzRnTWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qRXdNd29nSUNBZ0x5OGdZWE56WlhKMElHdGxlU0JwYmlCelpXeG1MbkpwWkdWekxDQWlVbWxrWlNCa2IyVnpJRzV2ZENCbGVHbHpkQ0lLSUNBZ0lHSnZlRjlzWlc0S0lDQWdJR0oxY25rZ01Rb2dJQ0FnWVhOelpYSjBJQzh2SUZKcFpHVWdaRzlsY3lCdWIzUWdaWGhwYzNRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hNRFVLSUNBZ0lDOHZJSEpwWkdVZ1BTQnpaV3htTG5KcFpHVnpXMnRsZVYwdVkyOXdlU2dwQ2lBZ0lDQmliM2hmWjJWMENpQWdJQ0J6ZDJGd0NpQWdJQ0JrZFhBS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ1lYTnpaWEowSUM4dklHTm9aV05ySUhObGJHWXVjbWxrWlhNZ1pXNTBjbmtnWlhocGMzUnpDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRBMkNpQWdJQ0F2THlCaGMzTmxjblFnY21sa1pTNXpkR0YwZFhNdWJtRjBhWFpsSUQwOUlGTlVRVlJWVTE5Q1QwOUxSVVFzSUNKU2FXUmxJR2x6SUc1dmRDQnBiaUJDVDA5TFJVUWdjM1JoZEhWeklnb2dJQ0FnY0hWemFHbHVkQ0EzTWlBdkx5QTNNZ29nSUNBZ1oyVjBZbmwwWlFvZ0lDQWdJUW9nSUNBZ1lYTnpaWEowSUM4dklGSnBaR1VnYVhNZ2JtOTBJR2x1SUVKUFQwdEZSQ0J6ZEdGMGRYTUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TURnS0lDQWdJQzh2SUZSNGJpNXpaVzVrWlhJZ1BUMGdjbWxrWlhJdWJtRjBhWFpsSUc5eUlGUjRiaTV6Wlc1a1pYSWdQVDBnY21sa1pTNWtjbWwyWlhJdWJtRjBhWFpsQ2lBZ0lDQjBlRzRnVTJWdVpHVnlDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUSUtJQ0FnSUQwOUNpQWdJQ0JpYm5vZ1kyRnVZMlZzWDNSeWFYQmZZbTl2YkY5MGNuVmxRRElLSUNBZ0lIUjRiaUJUWlc1a1pYSUtJQ0FnSUdaeVlXMWxYMlJwWnlBeENpQWdJQ0JsZUhSeVlXTjBJRE15SURNeUlDOHZJRzl1SUdWeWNtOXlPaUJKYm1SbGVDQmhZMk5sYzNNZ2FYTWdiM1YwSUc5bUlHSnZkVzVrY3dvZ0lDQWdQVDBLSUNBZ0lHSjZJR05oYm1ObGJGOTBjbWx3WDJKdmIyeGZabUZzYzJWQU13b0tZMkZ1WTJWc1gzUnlhWEJmWW05dmJGOTBjblZsUURJNkNpQWdJQ0JwYm5Salh6QWdMeThnTVFvS1kyRnVZMlZzWDNSeWFYQmZZbTl2YkY5dFpYSm5aVUEwT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qRXdOeTB4TURrS0lDQWdJQzh2SUdGemMyVnlkQ0FvQ2lBZ0lDQXZMeUFnSUNBZ1ZIaHVMbk5sYm1SbGNpQTlQU0J5YVdSbGNpNXVZWFJwZG1VZ2IzSWdWSGh1TG5ObGJtUmxjaUE5UFNCeWFXUmxMbVJ5YVhabGNpNXVZWFJwZG1VS0lDQWdJQzh2SUNrc0lDSlBibXg1SUhKcFpHVnlJRzl5SUdSeWFYWmxjaUJqWVc0Z1kyRnVZMlZzSWdvZ0lDQWdZWE56WlhKMElDOHZJRTl1YkhrZ2NtbGtaWElnYjNJZ1pISnBkbVZ5SUdOaGJpQmpZVzVqWld3S0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hNVEVLSUNBZ0lDOHZJR1poY21VZ1BTQnlhV1JsTG1GdGIzVnVkQzV1WVhScGRtVUtJQ0FnSUdaeVlXMWxYMlJwWnlBeENpQWdJQ0JrZFhBS0lDQWdJR1Y0ZEhKaFkzUWdOalFnT0NBdkx5QnZiaUJsY25KdmNqb2dTVzVrWlhnZ1lXTmpaWE56SUdseklHOTFkQ0J2WmlCaWIzVnVaSE1LSUNBZ0lHUnBaeUF4Q2lBZ0lDQndkWE5vYVc1MElEWTBJQzh2SURZMENpQWdJQ0JsZUhSeVlXTjBYM1ZwYm5RMk5Bb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakV4TWdvZ0lDQWdMeThnWkhKcGRtVnlJRDBnY21sa1pTNWtjbWwyWlhJS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ1pYaDBjbUZqZENBek1pQXpNaUF2THlCdmJpQmxjbkp2Y2pvZ1NXNWtaWGdnWVdOalpYTnpJR2x6SUc5MWRDQnZaaUJpYjNWdVpITUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TVRRS0lDQWdJQzh2SUhKbFpuVnVaRjloYlc5MWJuUWdQU0JtWVhKbElDc2dWVWx1ZERZMEtFSlBXRjlOUWxJcENpQWdJQ0J6ZDJGd0NpQWdJQ0JwYm5SaklEUWdMeThnTkRjM01EQUtJQ0FnSUNzS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hNVFlLSUNBZ0lDOHZJR1JsYkNCelpXeG1MbkpwWkdWelcydGxlVjBLSUNBZ0lHWnlZVzFsWDJScFp5QXdDaUFnSUNCaWIzaGZaR1ZzQ2lBZ0lDQndiM0FLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveE1UZ0tJQ0FnSUM4dklHbDBlRzR1VUdGNWJXVnVkQ2h5WldObGFYWmxjajF5YVdSbGNpNXVZWFJwZG1Vc0lHRnRiM1Z1ZEQxeVpXWjFibVJmWVcxdmRXNTBMQ0JtWldVOU1Da3VjM1ZpYldsMEtDa0tJQ0FnSUdsMGVHNWZZbVZuYVc0S0lDQWdJR2wwZUc1ZlptbGxiR1FnUVcxdmRXNTBDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUSUtJQ0FnSUdsMGVHNWZabWxsYkdRZ1VtVmpaV2wyWlhJS0lDQWdJR2x1ZEdOZk1DQXZMeUJ3WVhrS0lDQWdJR2wwZUc1ZlptbGxiR1FnVkhsd1pVVnVkVzBLSUNBZ0lHbHVkR05mTVNBdkx5QXdDaUFnSUNCcGRIaHVYMlpwWld4a0lFWmxaUW9nSUNBZ2FYUjRibDl6ZFdKdGFYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TVRrS0lDQWdJQzh2SUdGeVl6UXVaVzFwZENnaVEyRnVZMlZzYkdWa0tITjBjbWx1Wnl4aFpHUnlaWE56TEdGa1pISmxjM01zZFdsdWREWTBLU0lzSUhKcFpHVmZhV1FzSUhKcFpHVnlMQ0JrY21sMlpYSXNJR0Z0YjNWdWRGOWhjbU0wS1FvZ0lDQWdZbmwwWldOZk1DQXZMeUF3ZURBd05HRUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE1nb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdabkpoYldWZlpHbG5JQzB4Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR0o1ZEdWaklEUWdMeThnYldWMGFHOWtJQ0pEWVc1alpXeHNaV1FvYzNSeWFXNW5MR0ZrWkhKbGMzTXNZV1JrY21WemN5eDFhVzUwTmpRcElnb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tJQ0FnSUhKbGRITjFZZ29LWTJGdVkyVnNYM1J5YVhCZlltOXZiRjltWVd4elpVQXpPZ29nSUNBZ2FXNTBZMTh4SUM4dklEQUtJQ0FnSUdJZ1kyRnVZMlZzWDNSeWFYQmZZbTl2YkY5dFpYSm5aVUEwQ2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekxuSnBaR1ZmWlhOamNtOTNMbU52Ym5SeVlXTjBMbEpwWkdWRmMyTnliM2N1YzNSaGNuUmZjbWxrWlNoeWFXUmxjam9nWW5sMFpYTXNJSEpwWkdWZmFXUTZJR0o1ZEdWektTQXRQaUIyYjJsa09ncHpkR0Z5ZEY5eWFXUmxPZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pFeU1TMHhNaklLSUNBZ0lDOHZJRUJoY21NMExtRmlhVzFsZEdodlpBb2dJQ0FnTHk4Z1pHVm1JSE4wWVhKMFgzSnBaR1VvYzJWc1ppd2djbWxrWlhJNklHRnlZelF1UVdSa2NtVnpjeXdnY21sa1pWOXBaRG9nWVhKak5DNVRkSEpwYm1jcElDMCtJRTV2Ym1VNkNpQWdJQ0J3Y205MGJ5QXlJREFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveE1qTUtJQ0FnSUM4dklHdGxlU0E5SUc5d0xuTm9ZVEkxTmloeWFXUmxjaTVpZVhSbGN5QXJJSEpwWkdWZmFXUXVZbmwwWlhNcENpQWdJQ0JtY21GdFpWOWthV2NnTFRJS0lDQWdJR1p5WVcxbFgyUnBaeUF0TVFvZ0lDQWdZMjl1WTJGMENpQWdJQ0J6YUdFeU5UWUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TWpRS0lDQWdJQzh2SUdGemMyVnlkQ0JyWlhrZ2FXNGdjMlZzWmk1eWFXUmxjeXdnSWxKcFpHVWdaRzlsY3lCdWIzUWdaWGhwYzNRaUNpQWdJQ0JrZFhBS0lDQWdJR0p2ZUY5c1pXNEtJQ0FnSUdKMWNua2dNUW9nSUNBZ1lYTnpaWEowSUM4dklGSnBaR1VnWkc5bGN5QnViM1FnWlhocGMzUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TWpZS0lDQWdJQzh2SUhKcFpHVWdQU0J6Wld4bUxuSnBaR1Z6VzJ0bGVWMHVZMjl3ZVNncENpQWdJQ0JrZFhBS0lDQWdJR0p2ZUY5blpYUUtJQ0FnSUdGemMyVnlkQ0F2THlCamFHVmpheUJ6Wld4bUxuSnBaR1Z6SUdWdWRISjVJR1Y0YVhOMGN3b2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakV5TndvZ0lDQWdMeThnWVhOelpYSjBJRlI0Ymk1elpXNWtaWElnUFQwZ2NtbGtaUzVrY21sMlpYSXVibUYwYVhabExDQWlUMjVzZVNCa2NtbDJaWElnWTJGdUlITjBZWEowSUhKcFpHVWlDaUFnSUNCMGVHNGdVMlZ1WkdWeUNpQWdJQ0JrYVdjZ01Rb2dJQ0FnWlhoMGNtRmpkQ0F6TWlBek1pQXZMeUJ2YmlCbGNuSnZjam9nU1c1a1pYZ2dZV05qWlhOeklHbHpJRzkxZENCdlppQmliM1Z1WkhNS0lDQWdJSE4zWVhBS0lDQWdJR1JwWnlBeENpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJRTl1YkhrZ1pISnBkbVZ5SUdOaGJpQnpkR0Z5ZENCeWFXUmxDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRJNENpQWdJQ0F2THlCaGMzTmxjblFnY21sa1pTNXpkR0YwZFhNdWJtRjBhWFpsSUQwOUlGTlVRVlJWVTE5Q1QwOUxSVVFzSUNKU2FXUmxJR2x6SUc1dmRDQnBiaUJDVDA5TFJVUWdjM1JoZEhWeklnb2dJQ0FnWkdsbklERUtJQ0FnSUhCMWMyaHBiblFnTnpJZ0x5OGdOeklLSUNBZ0lHZGxkR0o1ZEdVS0lDQWdJQ0VLSUNBZ0lHRnpjMlZ5ZENBdkx5QlNhV1JsSUdseklHNXZkQ0JwYmlCQ1QwOUxSVVFnYzNSaGRIVnpDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRNeENpQWdJQ0F2THlCeWFXUmxjajF5YVdSbExuSnBaR1Z5TEFvZ0lDQWdaR2xuSURFS0lDQWdJR1Y0ZEhKaFkzUWdNQ0F6TWlBdkx5QnZiaUJsY25KdmNqb2dTVzVrWlhnZ1lXTmpaWE56SUdseklHOTFkQ0J2WmlCaWIzVnVaSE1LSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveE16TUtJQ0FnSUM4dklHRnRiM1Z1ZEQxeWFXUmxMbUZ0YjNWdWRDd0tJQ0FnSUdScFp5QXlDaUFnSUNCbGVIUnlZV04wSURZMElEZ2dMeThnYjI0Z1pYSnliM0k2SUVsdVpHVjRJR0ZqWTJWemN5QnBjeUJ2ZFhRZ2IyWWdZbTkxYm1SekNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNVE0xQ2lBZ0lDQXZMeUJ5YjNWdVpEMXlhV1JsTG5KdmRXNWtMQW9nSUNBZ2RXNWpiM1psY2lBekNpQWdJQ0JsZUhSeVlXTjBJRGN6SURnZ0x5OGdiMjRnWlhKeWIzSTZJRWx1WkdWNElHRmpZMlZ6Y3lCcGN5QnZkWFFnYjJZZ1ltOTFibVJ6Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UTXdMVEV6TmdvZ0lDQWdMeThnYzJWc1ppNXlhV1JsYzF0clpYbGRJRDBnVW1sa1pWTjBZWFJsS0FvZ0lDQWdMeThnSUNBZ0lISnBaR1Z5UFhKcFpHVXVjbWxrWlhJc0NpQWdJQ0F2THlBZ0lDQWdaSEpwZG1WeVBYSnBaR1V1WkhKcGRtVnlMQW9nSUNBZ0x5OGdJQ0FnSUdGdGIzVnVkRDF5YVdSbExtRnRiM1Z1ZEN3S0lDQWdJQzh2SUNBZ0lDQnpkR0YwZFhNOVlYSmpOQzVWU1c1ME9DaFRWRUZVVlZOZlUxUkJVbFJGUkNrc0NpQWdJQ0F2THlBZ0lDQWdjbTkxYm1ROWNtbGtaUzV5YjNWdVpDd0tJQ0FnSUM4dklDa0tJQ0FnSUhWdVkyOTJaWElnTWdvZ0lDQWdaR2xuSURNS0lDQWdJR052Ym1OaGRBb2dJQ0FnWkdsbklESUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pFek5Bb2dJQ0FnTHk4Z2MzUmhkSFZ6UFdGeVl6UXVWVWx1ZERnb1UxUkJWRlZUWDFOVVFWSlVSVVFwTEFvZ0lDQWdjSFZ6YUdKNWRHVnpJREI0TURFS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hNekF0TVRNMkNpQWdJQ0F2THlCelpXeG1MbkpwWkdWelcydGxlVjBnUFNCU2FXUmxVM1JoZEdVb0NpQWdJQ0F2THlBZ0lDQWdjbWxrWlhJOWNtbGtaUzV5YVdSbGNpd0tJQ0FnSUM4dklDQWdJQ0JrY21sMlpYSTljbWxrWlM1a2NtbDJaWElzQ2lBZ0lDQXZMeUFnSUNBZ1lXMXZkVzUwUFhKcFpHVXVZVzF2ZFc1MExBb2dJQ0FnTHk4Z0lDQWdJSE4wWVhSMWN6MWhjbU0wTGxWSmJuUTRLRk5VUVZSVlUxOVRWRUZTVkVWRUtTd0tJQ0FnSUM4dklDQWdJQ0J5YjNWdVpEMXlhV1JsTG5KdmRXNWtMQW9nSUNBZ0x5OGdLUW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSFZ1WTI5MlpYSWdNd29nSUNBZ2MzZGhjQW9nSUNBZ1ltOTRYM0IxZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qRXpPQW9nSUNBZ0x5OGdZWEpqTkM1bGJXbDBLQ0pUZEdGeWRHVmtLSE4wY21sdVp5eGhaR1J5WlhOekxHRmtaSEpsYzNNc2RXbHVkRFkwS1NJc0lISnBaR1ZmYVdRc0lISnBaR1Z5TENCeWFXUmxMbVJ5YVhabGNpd2djbWxrWlM1aGJXOTFiblFwQ2lBZ0lDQmllWFJsWTE4d0lDOHZJREI0TURBMFlRb2dJQ0FnWm5KaGJXVmZaR2xuSUMweUNpQWdJQ0JqYjI1allYUUtJQ0FnSUhWdVkyOTJaWElnTWdvZ0lDQWdZMjl1WTJGMENpQWdJQ0J6ZDJGd0NpQWdJQ0JqYjI1allYUUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE1Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCd2RYTm9ZbmwwWlhNZ01IaGhPR1JoTldWa09TQXZMeUJ0WlhSb2IyUWdJbE4wWVhKMFpXUW9jM1J5YVc1bkxHRmtaSEpsYzNNc1lXUmtjbVZ6Y3l4MWFXNTBOalFwSWdvZ0lDQWdjM2RoY0FvZ0lDQWdZMjl1WTJGMENpQWdJQ0JzYjJjS0lDQWdJSEpsZEhOMVlnb0tDaTh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTV5YVdSbFgyVnpZM0p2ZHk1amIyNTBjbUZqZEM1U2FXUmxSWE5qY205M0xtMWhjbXRmWkhKdmNHOW1aaWh5YVdSbGNqb2dZbmwwWlhNc0lISnBaR1ZmYVdRNklHSjVkR1Z6S1NBdFBpQjJiMmxrT2dwdFlYSnJYMlJ5YjNCdlptWTZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRRd0xURTBNUW9nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0NpQWdJQ0F2THlCa1pXWWdiV0Z5YTE5a2NtOXdiMlptS0hObGJHWXNJSEpwWkdWeU9pQmhjbU0wTGtGa1pISmxjM01zSUhKcFpHVmZhV1E2SUdGeVl6UXVVM1J5YVc1bktTQXRQaUJPYjI1bE9nb2dJQ0FnY0hKdmRHOGdNaUF3Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UUXlDaUFnSUNBdkx5QnJaWGtnUFNCdmNDNXphR0V5TlRZb2NtbGtaWEl1WW5sMFpYTWdLeUJ5YVdSbFgybGtMbUo1ZEdWektRb2dJQ0FnWm5KaGJXVmZaR2xuSUMweUNpQWdJQ0JtY21GdFpWOWthV2NnTFRFS0lDQWdJR052Ym1OaGRBb2dJQ0FnYzJoaE1qVTJDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRRekNpQWdJQ0F2THlCaGMzTmxjblFnYTJWNUlHbHVJSE5sYkdZdWNtbGtaWE1zSUNKU2FXUmxJR1J2WlhNZ2JtOTBJR1Y0YVhOMElnb2dJQ0FnWkhWd0NpQWdJQ0JpYjNoZmJHVnVDaUFnSUNCaWRYSjVJREVLSUNBZ0lHRnpjMlZ5ZENBdkx5QlNhV1JsSUdSdlpYTWdibTkwSUdWNGFYTjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRRMUNpQWdJQ0F2THlCeWFXUmxJRDBnYzJWc1ppNXlhV1JsYzF0clpYbGRMbU52Y0hrb0tRb2dJQ0FnWkhWd0NpQWdJQ0JpYjNoZloyVjBDaUFnSUNCaGMzTmxjblFnTHk4Z1kyaGxZMnNnYzJWc1ppNXlhV1JsY3lCbGJuUnllU0JsZUdsemRITUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TkRZS0lDQWdJQzh2SUdGemMyVnlkQ0JVZUc0dWMyVnVaR1Z5SUQwOUlISnBaR1V1WkhKcGRtVnlMbTVoZEdsMlpTd2dJazl1YkhrZ1pISnBkbVZ5SUdOaGJpQnRZWEpySUdSeWIzQnZabVlpQ2lBZ0lDQjBlRzRnVTJWdVpHVnlDaUFnSUNCa2FXY2dNUW9nSUNBZ1pYaDBjbUZqZENBek1pQXpNaUF2THlCdmJpQmxjbkp2Y2pvZ1NXNWtaWGdnWVdOalpYTnpJR2x6SUc5MWRDQnZaaUJpYjNWdVpITUtJQ0FnSUhOM1lYQUtJQ0FnSUdScFp5QXhDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUU5dWJIa2daSEpwZG1WeUlHTmhiaUJ0WVhKcklHUnliM0J2Wm1ZS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hORGNLSUNBZ0lDOHZJR0Z6YzJWeWRDQnlhV1JsTG5OMFlYUjFjeTV1WVhScGRtVWdQVDBnVTFSQlZGVlRYMU5VUVZKVVJVUXNJQ0pTYVdSbElHbHpJRzV2ZENCcGJpQlRWRUZTVkVWRUlITjBZWFIxY3lJS0lDQWdJR1JwWnlBeENpQWdJQ0J3ZFhOb2FXNTBJRGN5SUM4dklEY3lDaUFnSUNCblpYUmllWFJsQ2lBZ0lDQnBiblJqWHpBZ0x5OGdNUW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCU2FXUmxJR2x6SUc1dmRDQnBiaUJUVkVGU1ZFVkVJSE4wWVhSMWN3b2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakUxTUFvZ0lDQWdMeThnY21sa1pYSTljbWxrWlM1eWFXUmxjaXdLSUNBZ0lHUnBaeUF4Q2lBZ0lDQmxlSFJ5WVdOMElEQWdNeklnTHk4Z2IyNGdaWEp5YjNJNklFbHVaR1Y0SUdGalkyVnpjeUJwY3lCdmRYUWdiMllnWW05MWJtUnpDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRVeUNpQWdJQ0F2THlCaGJXOTFiblE5Y21sa1pTNWhiVzkxYm5Rc0NpQWdJQ0IxYm1OdmRtVnlJRElLSUNBZ0lHVjRkSEpoWTNRZ05qUWdPQ0F2THlCdmJpQmxjbkp2Y2pvZ1NXNWtaWGdnWVdOalpYTnpJR2x6SUc5MWRDQnZaaUJpYjNWdVpITUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TlRRS0lDQWdJQzh2SUhKdmRXNWtQV0Z5WXpRdVZVbHVkRFkwS0Vkc2IySmhiQzV5YjNWdVpDa3NDaUFnSUNCbmJHOWlZV3dnVW05MWJtUUtJQ0FnSUdsMGIySUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94TkRrdE1UVTFDaUFnSUNBdkx5QnpaV3htTG5KcFpHVnpXMnRsZVYwZ1BTQlNhV1JsVTNSaGRHVW9DaUFnSUNBdkx5QWdJQ0FnY21sa1pYSTljbWxrWlM1eWFXUmxjaXdLSUNBZ0lDOHZJQ0FnSUNCa2NtbDJaWEk5Y21sa1pTNWtjbWwyWlhJc0NpQWdJQ0F2THlBZ0lDQWdZVzF2ZFc1MFBYSnBaR1V1WVcxdmRXNTBMQW9nSUNBZ0x5OGdJQ0FnSUhOMFlYUjFjejFoY21NMExsVkpiblE0S0ZOVVFWUlZVMTlFVWs5UVVFVkVLU3dLSUNBZ0lDOHZJQ0FnSUNCeWIzVnVaRDFoY21NMExsVkpiblEyTkNoSGJHOWlZV3d1Y205MWJtUXBMQW9nSUNBZ0x5OGdLUW9nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JrYVdjZ013b2dJQ0FnWTI5dVkyRjBDaUFnSUNCa2FXY2dNZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UVXpDaUFnSUNBdkx5QnpkR0YwZFhNOVlYSmpOQzVWU1c1ME9DaFRWRUZVVlZOZlJGSlBVRkJGUkNrc0NpQWdJQ0J3ZFhOb1lubDBaWE1nTUhnd01nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakUwT1MweE5UVUtJQ0FnSUM4dklITmxiR1l1Y21sa1pYTmJhMlY1WFNBOUlGSnBaR1ZUZEdGMFpTZ0tJQ0FnSUM4dklDQWdJQ0J5YVdSbGNqMXlhV1JsTG5KcFpHVnlMQW9nSUNBZ0x5OGdJQ0FnSUdSeWFYWmxjajF5YVdSbExtUnlhWFpsY2l3S0lDQWdJQzh2SUNBZ0lDQmhiVzkxYm5ROWNtbGtaUzVoYlc5MWJuUXNDaUFnSUNBdkx5QWdJQ0FnYzNSaGRIVnpQV0Z5WXpRdVZVbHVkRGdvVTFSQlZGVlRYMFJTVDFCUVJVUXBMQW9nSUNBZ0x5OGdJQ0FnSUhKdmRXNWtQV0Z5WXpRdVZVbHVkRFkwS0Vkc2IySmhiQzV5YjNWdVpDa3NDaUFnSUNBdkx5QXBDaUFnSUNCamIyNWpZWFFLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdkVzVqYjNabGNpQXpDaUFnSUNCemQyRndDaUFnSUNCaWIzaGZjSFYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UVTNDaUFnSUNBdkx5QmhjbU0wTG1WdGFYUW9Ja1J5YjNCd1pXUW9jM1J5YVc1bkxHRmtaSEpsYzNNc1lXUmtjbVZ6Y3l4MWFXNTBOalFwSWl3Z2NtbGtaVjlwWkN3Z2NtbGtaWElzSUhKcFpHVXVaSEpwZG1WeUxDQnlhV1JsTG1GdGIzVnVkQ2tLSUNBZ0lHSjVkR1ZqWHpBZ0x5OGdNSGd3TURSaENpQWdJQ0JtY21GdFpWOWthV2NnTFRJS0lDQWdJR052Ym1OaGRBb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnWm5KaGJXVmZaR2xuSUMweENpQWdJQ0JqYjI1allYUUtJQ0FnSUhCMWMyaGllWFJsY3lBd2VERXlPV1ZqWXpKaElDOHZJRzFsZEdodlpDQWlSSEp2Y0hCbFpDaHpkSEpwYm1jc1lXUmtjbVZ6Y3l4aFpHUnlaWE56TEhWcGJuUTJOQ2tpQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR3h2WndvZ0lDQWdjbVYwYzNWaUNnb0tMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMbkpwWkdWZlpYTmpjbTkzTG1OdmJuUnlZV04wTGxKcFpHVkZjMk55YjNjdVkyOXVabWx5YlY5amIyMXdiR1YwWlNoeWFXUmxjam9nWW5sMFpYTXNJSEpwWkdWZmFXUTZJR0o1ZEdWektTQXRQaUIyYjJsa09ncGpiMjVtYVhKdFgyTnZiWEJzWlhSbE9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakUxT1MweE5qQUtJQ0FnSUM4dklFQmhjbU0wTG1GaWFXMWxkR2h2WkFvZ0lDQWdMeThnWkdWbUlHTnZibVpwY20xZlkyOXRjR3hsZEdVb2MyVnNaaXdnY21sa1pYSTZJR0Z5WXpRdVFXUmtjbVZ6Y3l3Z2NtbGtaVjlwWkRvZ1lYSmpOQzVUZEhKcGJtY3BJQzArSUU1dmJtVTZDaUFnSUNCd2NtOTBieUF5SURBS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hOakVLSUNBZ0lDOHZJR3RsZVNBOUlHOXdMbk5vWVRJMU5paHlhV1JsY2k1aWVYUmxjeUFySUhKcFpHVmZhV1F1WW5sMFpYTXBDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUSUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE1Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemFHRXlOVFlLSUNBZ0lHUjFjRzRnTWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qRTJNZ29nSUNBZ0x5OGdZWE56WlhKMElHdGxlU0JwYmlCelpXeG1MbkpwWkdWekxDQWlVbWxrWlNCa2IyVnpJRzV2ZENCbGVHbHpkQ0lLSUNBZ0lHSnZlRjlzWlc0S0lDQWdJR0oxY25rZ01Rb2dJQ0FnWVhOelpYSjBJQzh2SUZKcFpHVWdaRzlsY3lCdWIzUWdaWGhwYzNRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hOalFLSUNBZ0lDOHZJSEpwWkdVZ1BTQnpaV3htTG5KcFpHVnpXMnRsZVYwdVkyOXdlU2dwQ2lBZ0lDQmliM2hmWjJWMENpQWdJQ0J6ZDJGd0NpQWdJQ0JrZFhBS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ1lYTnpaWEowSUM4dklHTm9aV05ySUhObGJHWXVjbWxrWlhNZ1pXNTBjbmtnWlhocGMzUnpDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRZMUNpQWdJQ0F2THlCaGMzTmxjblFnVkhodUxuTmxibVJsY2lBOVBTQnlhV1JsY2k1dVlYUnBkbVVzSUNKUGJteDVJSEpwWkdWeUlHTmhiaUJqYjI1bWFYSnRJR052YlhCc1pYUnBiMjRpQ2lBZ0lDQjBlRzRnVTJWdVpHVnlDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUSUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnVDI1c2VTQnlhV1JsY2lCallXNGdZMjl1Wm1seWJTQmpiMjF3YkdWMGFXOXVDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRZMkNpQWdJQ0F2THlCemRHRjBkWE1nUFNCeWFXUmxMbk4wWVhSMWN5NXVZWFJwZG1VS0lDQWdJSEIxYzJocGJuUWdOeklnTHk4Z056SUtJQ0FnSUdkbGRHSjVkR1VLSUNBZ0lHUjFjQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pFMk9Bb2dJQ0FnTHk4Z2MzUmhkSFZ6SUQwOUlGTlVRVlJWVTE5VFZFRlNWRVZFSUc5eUlITjBZWFIxY3lBOVBTQlRWRUZVVlZOZlJGSlBVRkJGUkFvZ0lDQWdhVzUwWTE4d0lDOHZJREVLSUNBZ0lEMDlDaUFnSUNCaWJub2dZMjl1Wm1seWJWOWpiMjF3YkdWMFpWOWliMjlzWDNSeWRXVkFNZ29nSUNBZ1puSmhiV1ZmWkdsbklESUtJQ0FnSUdsdWRHTmZNaUF2THlBeUNpQWdJQ0E5UFFvZ0lDQWdZbm9nWTI5dVptbHliVjlqYjIxd2JHVjBaVjlpYjI5c1gyWmhiSE5sUURNS0NtTnZibVpwY20xZlkyOXRjR3hsZEdWZlltOXZiRjkwY25WbFFESTZDaUFnSUNCcGJuUmpYekFnTHk4Z01Rb0tZMjl1Wm1seWJWOWpiMjF3YkdWMFpWOWliMjlzWDIxbGNtZGxRRFE2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UWTNMVEUyT1FvZ0lDQWdMeThnWVhOelpYSjBJQ2dLSUNBZ0lDOHZJQ0FnSUNCemRHRjBkWE1nUFQwZ1UxUkJWRlZUWDFOVVFWSlVSVVFnYjNJZ2MzUmhkSFZ6SUQwOUlGTlVRVlJWVTE5RVVrOVFVRVZFQ2lBZ0lDQXZMeUFwTENBaVVtbGtaU0J0ZFhOMElHSmxJRk5VUVZKVVJVUWdiM0lnUkZKUFVGQkZSQ0lLSUNBZ0lHRnpjMlZ5ZENBdkx5QlNhV1JsSUcxMWMzUWdZbVVnVTFSQlVsUkZSQ0J2Y2lCRVVrOVFVRVZFQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UY3hDaUFnSUNBdkx5Qm1ZWEpsSUQwZ2NtbGtaUzVoYlc5MWJuUXVibUYwYVhabENpQWdJQ0JtY21GdFpWOWthV2NnTVFvZ0lDQWdaSFZ3Q2lBZ0lDQmxlSFJ5WVdOMElEWTBJRGdnTHk4Z2IyNGdaWEp5YjNJNklFbHVaR1Y0SUdGalkyVnpjeUJwY3lCdmRYUWdiMllnWW05MWJtUnpDaUFnSUNCa2FXY2dNUW9nSUNBZ2NIVnphR2x1ZENBMk5DQXZMeUEyTkFvZ0lDQWdaWGgwY21GamRGOTFhVzUwTmpRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hOeklLSUNBZ0lDOHZJR1J5YVhabGNpQTlJSEpwWkdVdVpISnBkbVZ5Q2lBZ0lDQjFibU52ZG1WeUlESUtJQ0FnSUdWNGRISmhZM1FnTXpJZ016SWdMeThnYjI0Z1pYSnliM0k2SUVsdVpHVjRJR0ZqWTJWemN5QnBjeUJ2ZFhRZ2IyWWdZbTkxYm1SekNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNVGMxQ2lBZ0lDQXZMeUJrWld3Z2MyVnNaaTV5YVdSbGMxdHJaWGxkQ2lBZ0lDQm1jbUZ0WlY5a2FXY2dNQW9nSUNBZ1ltOTRYMlJsYkFvZ0lDQWdjRzl3Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1UYzNDaUFnSUNBdkx5QnBkSGh1TGxCaGVXMWxiblFvY21WalpXbDJaWEk5WkhKcGRtVnlMbTVoZEdsMlpTd2dZVzF2ZFc1MFBXWmhjbVVzSUdabFpUMHdLUzV6ZFdKdGFYUW9LUW9nSUNBZ2FYUjRibDlpWldkcGJnb2dJQ0FnYzNkaGNBb2dJQ0FnYVhSNGJsOW1hV1ZzWkNCQmJXOTFiblFLSUNBZ0lHUjFjQW9nSUNBZ2FYUjRibDltYVdWc1pDQlNaV05sYVhabGNnb2dJQ0FnYVc1MFkxOHdJQzh2SUhCaGVRb2dJQ0FnYVhSNGJsOW1hV1ZzWkNCVWVYQmxSVzUxYlFvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHbDBlRzVmWm1sbGJHUWdSbVZsQ2lBZ0lDQnBkSGh1WDNOMVltMXBkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pFM09Bb2dJQ0FnTHk4Z2FYUjRiaTVRWVhsdFpXNTBLSEpsWTJWcGRtVnlQWEpwWkdWeUxtNWhkR2wyWlN3Z1lXMXZkVzUwUFZWSmJuUTJOQ2hDVDFoZlRVSlNLU3dnWm1WbFBUQXBMbk4xWW0xcGRDZ3BDaUFnSUNCcGRIaHVYMkpsWjJsdUNpQWdJQ0JwYm5SaklEUWdMeThnTkRjM01EQUtJQ0FnSUdsMGVHNWZabWxsYkdRZ1FXMXZkVzUwQ2lBZ0lDQm1jbUZ0WlY5a2FXY2dMVElLSUNBZ0lHbDBlRzVmWm1sbGJHUWdVbVZqWldsMlpYSUtJQ0FnSUdsdWRHTmZNQ0F2THlCd1lYa0tJQ0FnSUdsMGVHNWZabWxsYkdRZ1ZIbHdaVVZ1ZFcwS0lDQWdJR2x1ZEdOZk1TQXZMeUF3Q2lBZ0lDQnBkSGh1WDJacFpXeGtJRVpsWlFvZ0lDQWdhWFI0Ymw5emRXSnRhWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveE9EQUtJQ0FnSUM4dklHRnlZelF1WlcxcGRDZ2lRMjl0Y0d4bGRHVmtLSE4wY21sdVp5eGhaR1J5WlhOekxHRmtaSEpsYzNNc2RXbHVkRFkwS1NJc0lISnBaR1ZmYVdRc0lISnBaR1Z5TENCa2NtbDJaWElzSUdGdGIzVnVkRjloY21NMEtRb2dJQ0FnWW5sMFpXTmZNQ0F2THlBd2VEQXdOR0VLSUNBZ0lHWnlZVzFsWDJScFp5QXRNZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnWm5KaGJXVmZaR2xuSUMweENpQWdJQ0JqYjI1allYUUtJQ0FnSUhCMWMyaGllWFJsY3lBd2VHSTNNR000WlRNNElDOHZJRzFsZEdodlpDQWlRMjl0Y0d4bGRHVmtLSE4wY21sdVp5eGhaR1J5WlhOekxHRmtaSEpsYzNNc2RXbHVkRFkwS1NJS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnYkc5bkNpQWdJQ0J5WlhSemRXSUtDbU52Ym1acGNtMWZZMjl0Y0d4bGRHVmZZbTl2YkY5bVlXeHpaVUF6T2dvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHSWdZMjl1Wm1seWJWOWpiMjF3YkdWMFpWOWliMjlzWDIxbGNtZGxRRFFLQ2dvdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdWNtbGtaVjlsYzJOeWIzY3VZMjl1ZEhKaFkzUXVVbWxrWlVWelkzSnZkeTVqYkdGcGJWOWhablJsY2w5MGFXMWxiM1YwS0hKcFpHVnlPaUJpZVhSbGN5d2djbWxrWlY5cFpEb2dZbmwwWlhNcElDMCtJSFp2YVdRNkNtTnNZV2x0WDJGbWRHVnlYM1JwYldWdmRYUTZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TVRneUxURTRNd29nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0NpQWdJQ0F2THlCa1pXWWdZMnhoYVcxZllXWjBaWEpmZEdsdFpXOTFkQ2h6Wld4bUxDQnlhV1JsY2pvZ1lYSmpOQzVCWkdSeVpYTnpMQ0J5YVdSbFgybGtPaUJoY21NMExsTjBjbWx1WnlrZ0xUNGdUbTl1WlRvS0lDQWdJSEJ5YjNSdklESWdNQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pFNE5Bb2dJQ0FnTHk4Z2EyVjVJRDBnYjNBdWMyaGhNalUyS0hKcFpHVnlMbUo1ZEdWeklDc2djbWxrWlY5cFpDNWllWFJsY3lrS0lDQWdJR1p5WVcxbFgyUnBaeUF0TWdvZ0lDQWdabkpoYldWZlpHbG5JQzB4Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE5vWVRJMU5nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakU0TlFvZ0lDQWdMeThnWVhOelpYSjBJR3RsZVNCcGJpQnpaV3htTG5KcFpHVnpMQ0FpVW1sa1pTQmtiMlZ6SUc1dmRDQmxlR2x6ZENJS0lDQWdJR1IxY0FvZ0lDQWdZbTk0WDJ4bGJnb2dJQ0FnWW5WeWVTQXhDaUFnSUNCaGMzTmxjblFnTHk4Z1VtbGtaU0JrYjJWeklHNXZkQ0JsZUdsemRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakU0TndvZ0lDQWdMeThnY21sa1pTQTlJSE5sYkdZdWNtbGtaWE5iYTJWNVhTNWpiM0I1S0NrS0lDQWdJR1IxY0FvZ0lDQWdZbTk0WDJkbGRBb2dJQ0FnWVhOelpYSjBJQzh2SUdOb1pXTnJJSE5sYkdZdWNtbGtaWE1nWlc1MGNua2daWGhwYzNSekNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNVGc0Q2lBZ0lDQXZMeUJoYzNObGNuUWdWSGh1TG5ObGJtUmxjaUE5UFNCeWFXUmxMbVJ5YVhabGNpNXVZWFJwZG1Vc0lDSlBibXg1SUdSeWFYWmxjaUJqWVc0Z1kyeGhhVzBnWVdaMFpYSWdkR2x0Wlc5MWRDSUtJQ0FnSUhSNGJpQlRaVzVrWlhJS0lDQWdJR1JwWnlBeENpQWdJQ0JsZUhSeVlXTjBJRE15SURNeUlDOHZJRzl1SUdWeWNtOXlPaUJKYm1SbGVDQmhZMk5sYzNNZ2FYTWdiM1YwSUc5bUlHSnZkVzVrY3dvZ0lDQWdjM2RoY0FvZ0lDQWdaR2xuSURFS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdUMjVzZVNCa2NtbDJaWElnWTJGdUlHTnNZV2x0SUdGbWRHVnlJSFJwYldWdmRYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94T0RrS0lDQWdJQzh2SUdGemMyVnlkQ0J5YVdSbExuTjBZWFIxY3k1dVlYUnBkbVVnUFQwZ1UxUkJWRlZUWDBSU1QxQlFSVVFzSUNKU2FXUmxJRzExYzNRZ1ltVWdhVzRnUkZKUFVGQkZSQ0J6ZEdGMGRYTWlDaUFnSUNCa2FXY2dNUW9nSUNBZ2NIVnphR2x1ZENBM01pQXZMeUEzTWdvZ0lDQWdaMlYwWW5sMFpRb2dJQ0FnYVc1MFkxOHlJQzh2SURJS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdVbWxrWlNCdGRYTjBJR0psSUdsdUlFUlNUMUJRUlVRZ2MzUmhkSFZ6Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1Ua3hDaUFnSUNBdkx5QkhiRzlpWVd3dWNtOTFibVFnUGowZ2NtbGtaUzV5YjNWdVpDNXVZWFJwZG1VZ0t5QnpaV3htTG5ScGJXVnZkWFJmY205MWJtUnpDaUFnSUNCbmJHOWlZV3dnVW05MWJtUUtJQ0FnSUdScFp5QXlDaUFnSUNCd2RYTm9hVzUwSURjeklDOHZJRGN6Q2lBZ0lDQmxlSFJ5WVdOMFgzVnBiblEyTkFvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHSjVkR1ZqWHpJZ0x5OGdJblJwYldWdmRYUmZjbTkxYm1Seklnb2dJQ0FnWVhCd1gyZHNiMkpoYkY5blpYUmZaWGdLSUNBZ0lHRnpjMlZ5ZENBdkx5QmphR1ZqYXlCelpXeG1MblJwYldWdmRYUmZjbTkxYm1SeklHVjRhWE4wY3dvZ0lDQWdLd29nSUNBZ1BqMEtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG94T1RBdE1Ua3lDaUFnSUNBdkx5QmhjM05sY25RZ0tBb2dJQ0FnTHk4Z0lDQWdJRWRzYjJKaGJDNXliM1Z1WkNBK1BTQnlhV1JsTG5KdmRXNWtMbTVoZEdsMlpTQXJJSE5sYkdZdWRHbHRaVzkxZEY5eWIzVnVaSE1LSUNBZ0lDOHZJQ2tzSUNKVWFXMWxiM1YwSUdoaGN5QnViM1FnWld4aGNITmxaQ0lLSUNBZ0lHRnpjMlZ5ZENBdkx5QlVhVzFsYjNWMElHaGhjeUJ1YjNRZ1pXeGhjSE5sWkFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qRTVOQW9nSUNBZ0x5OGdabUZ5WlNBOUlISnBaR1V1WVcxdmRXNTBMbTVoZEdsMlpRb2dJQ0FnWkdsbklERUtJQ0FnSUdWNGRISmhZM1FnTmpRZ09DQXZMeUJ2YmlCbGNuSnZjam9nU1c1a1pYZ2dZV05qWlhOeklHbHpJRzkxZENCdlppQmliM1Z1WkhNS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ2NIVnphR2x1ZENBMk5DQXZMeUEyTkFvZ0lDQWdaWGgwY21GamRGOTFhVzUwTmpRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3hPVGdLSUNBZ0lDOHZJR1JsYkNCelpXeG1MbkpwWkdWelcydGxlVjBLSUNBZ0lIVnVZMjkyWlhJZ013b2dJQ0FnWW05NFgyUmxiQW9nSUNBZ2NHOXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpBd0NpQWdJQ0F2THlCcGRIaHVMbEJoZVcxbGJuUW9jbVZqWldsMlpYSTlaSEpwZG1WeUxtNWhkR2wyWlN3Z1lXMXZkVzUwUFdaaGNtVXNJR1psWlQwd0tTNXpkV0p0YVhRb0tRb2dJQ0FnYVhSNGJsOWlaV2RwYmdvZ0lDQWdhWFI0Ymw5bWFXVnNaQ0JCYlc5MWJuUUtJQ0FnSUdScFp5QXhDaUFnSUNCcGRIaHVYMlpwWld4a0lGSmxZMlZwZG1WeUNpQWdJQ0JwYm5Salh6QWdMeThnY0dGNUNpQWdJQ0JwZEhodVgyWnBaV3hrSUZSNWNHVkZiblZ0Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNQW9nSUNBZ2FYUjRibDltYVdWc1pDQkdaV1VLSUNBZ0lHbDBlRzVmYzNWaWJXbDBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpBeENpQWdJQ0F2THlCcGRIaHVMbEJoZVcxbGJuUW9jbVZqWldsMlpYSTljbWxrWlhJdWJtRjBhWFpsTENCaGJXOTFiblE5VlVsdWREWTBLRUpQV0Y5TlFsSXBMQ0JtWldVOU1Da3VjM1ZpYldsMEtDa0tJQ0FnSUdsMGVHNWZZbVZuYVc0S0lDQWdJR2x1ZEdNZ05DQXZMeUEwTnpjd01Bb2dJQ0FnYVhSNGJsOW1hV1ZzWkNCQmJXOTFiblFLSUNBZ0lHWnlZVzFsWDJScFp5QXRNZ29nSUNBZ2FYUjRibDltYVdWc1pDQlNaV05sYVhabGNnb2dJQ0FnYVc1MFkxOHdJQzh2SUhCaGVRb2dJQ0FnYVhSNGJsOW1hV1ZzWkNCVWVYQmxSVzUxYlFvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHbDBlRzVmWm1sbGJHUWdSbVZsQ2lBZ0lDQnBkSGh1WDNOMVltMXBkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJd013b2dJQ0FnTHk4Z1lYSmpOQzVsYldsMEtDSkRiR0ZwYldWa0tITjBjbWx1Wnl4aFpHUnlaWE56TEdGa1pISmxjM01zZFdsdWREWTBLU0lzSUhKcFpHVmZhV1FzSUhKcFpHVnlMQ0JrY21sMlpYSXNJR0Z0YjNWdWRGOWhjbU0wS1FvZ0lDQWdZbmwwWldOZk1DQXZMeUF3ZURBd05HRUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE1nb2dJQ0FnWTI5dVkyRjBDaUFnSUNCMWJtTnZkbVZ5SURJS0lDQWdJR052Ym1OaGRBb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCbWNtRnRaVjlrYVdjZ0xURUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ2NIVnphR0o1ZEdWeklEQjRPV0ZtTURJNVl6TWdMeThnYldWMGFHOWtJQ0pEYkdGcGJXVmtLSE4wY21sdVp5eGhaR1J5WlhOekxHRmtaSEpsYzNNc2RXbHVkRFkwS1NJS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnYkc5bkNpQWdJQ0J5WlhSemRXSUtDZ292THlCemJXRnlkRjlqYjI1MGNtRmpkSE11Y21sa1pWOWxjMk55YjNjdVkyOXVkSEpoWTNRdVVtbGtaVVZ6WTNKdmR5NXlZV2x6WlY5a2FYTndkWFJsS0hKcFpHVnlPaUJpZVhSbGN5d2djbWxrWlY5cFpEb2dZbmwwWlhNcElDMCtJSFp2YVdRNkNuSmhhWE5sWDJScGMzQjFkR1U2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1qQTFMVEl3TmdvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtDaUFnSUNBdkx5QmtaV1lnY21GcGMyVmZaR2x6Y0hWMFpTaHpaV3htTENCeWFXUmxjam9nWVhKak5DNUJaR1J5WlhOekxDQnlhV1JsWDJsa09pQmhjbU0wTGxOMGNtbHVaeWtnTFQ0Z1RtOXVaVG9LSUNBZ0lIQnliM1J2SURJZ01Bb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakl3TndvZ0lDQWdMeThnYTJWNUlEMGdiM0F1YzJoaE1qVTJLSEpwWkdWeUxtSjVkR1Z6SUNzZ2NtbGtaVjlwWkM1aWVYUmxjeWtLSUNBZ0lHWnlZVzFsWDJScFp5QXRNZ29nSUNBZ1puSmhiV1ZmWkdsbklDMHhDaUFnSUNCamIyNWpZWFFLSUNBZ0lITm9ZVEkxTmdvZ0lDQWdaSFZ3YmlBeUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNakE0Q2lBZ0lDQXZMeUJoYzNObGNuUWdhMlY1SUdsdUlITmxiR1l1Y21sa1pYTXNJQ0pTYVdSbElHUnZaWE1nYm05MElHVjRhWE4wSWdvZ0lDQWdZbTk0WDJ4bGJnb2dJQ0FnWW5WeWVTQXhDaUFnSUNCaGMzTmxjblFnTHk4Z1VtbGtaU0JrYjJWeklHNXZkQ0JsZUdsemRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakl4TUFvZ0lDQWdMeThnY21sa1pTQTlJSE5sYkdZdWNtbGtaWE5iYTJWNVhTNWpiM0I1S0NrS0lDQWdJR0p2ZUY5blpYUUtJQ0FnSUhOM1lYQUtJQ0FnSUdSMWNBb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ2MyVnNaaTV5YVdSbGN5QmxiblJ5ZVNCbGVHbHpkSE1LSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU1URUtJQ0FnSUM4dklHRnpjMlZ5ZENCVWVHNHVjMlZ1WkdWeUlEMDlJSEpwWkdWeUxtNWhkR2wyWlN3Z0lrOXViSGtnY21sa1pYSWdZMkZ1SUhKaGFYTmxJR1JwYzNCMWRHVWlDaUFnSUNCMGVHNGdVMlZ1WkdWeUNpQWdJQ0JtY21GdFpWOWthV2NnTFRJS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdUMjVzZVNCeWFXUmxjaUJqWVc0Z2NtRnBjMlVnWkdsemNIVjBaUW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJeE13b2dJQ0FnTHk4Z2MzUmhkSFZ6SUQwZ2NtbGtaUzV6ZEdGMGRYTXVibUYwYVhabENpQWdJQ0J3ZFhOb2FXNTBJRGN5SUM4dklEY3lDaUFnSUNCblpYUmllWFJsQ2lBZ0lDQmtkWEFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU1UUUtJQ0FnSUM4dklHbG1JSE4wWVhSMWN5QTlQU0JUVkVGVVZWTmZVMVJCVWxSRlJEb0tJQ0FnSUdsdWRHTmZNQ0F2THlBeENpQWdJQ0E5UFFvZ0lDQWdZbTU2SUhKaGFYTmxYMlJwYzNCMWRHVmZZV1owWlhKZmFXWmZaV3h6WlVBMkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNakUyQ2lBZ0lDQXZMeUJsYkdsbUlITjBZWFIxY3lBOVBTQlRWRUZVVlZOZlJGSlBVRkJGUkRvS0lDQWdJR1p5WVcxbFgyUnBaeUF5Q2lBZ0lDQnBiblJqWHpJZ0x5OGdNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCU2FXUmxJR05oYm01dmRDQmlaU0JrYVhOd2RYUmxaQ0JwYmlCamRYSnlaVzUwSUhOMFlYUjFjd29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJeE9Bb2dJQ0FnTHk4Z1IyeHZZbUZzTG5KdmRXNWtJRHdnY21sa1pTNXliM1Z1WkM1dVlYUnBkbVVnS3lCelpXeG1MblJwYldWdmRYUmZjbTkxYm1SekNpQWdJQ0JuYkc5aVlXd2dVbTkxYm1RS0lDQWdJR1p5WVcxbFgyUnBaeUF4Q2lBZ0lDQndkWE5vYVc1MElEY3pJQzh2SURjekNpQWdJQ0JsZUhSeVlXTjBYM1ZwYm5RMk5Bb2dJQ0FnYVc1MFkxOHhJQzh2SURBS0lDQWdJR0o1ZEdWalh6SWdMeThnSW5ScGJXVnZkWFJmY205MWJtUnpJZ29nSUNBZ1lYQndYMmRzYjJKaGJGOW5aWFJmWlhnS0lDQWdJR0Z6YzJWeWRDQXZMeUJqYUdWamF5QnpaV3htTG5ScGJXVnZkWFJmY205MWJtUnpJR1Y0YVhOMGN3b2dJQ0FnS3dvZ0lDQWdQQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJeE55MHlNVGtLSUNBZ0lDOHZJR0Z6YzJWeWRDQW9DaUFnSUNBdkx5QWdJQ0FnUjJ4dlltRnNMbkp2ZFc1a0lEd2djbWxrWlM1eWIzVnVaQzV1WVhScGRtVWdLeUJ6Wld4bUxuUnBiV1Z2ZFhSZmNtOTFibVJ6Q2lBZ0lDQXZMeUFwTENBaVZHbHRaVzkxZENCb1lYTWdZV3h5WldGa2VTQmxiR0Z3YzJWa0lnb2dJQ0FnWVhOelpYSjBJQzh2SUZScGJXVnZkWFFnYUdGeklHRnNjbVZoWkhrZ1pXeGhjSE5sWkFvS2NtRnBjMlZmWkdsemNIVjBaVjloWm5SbGNsOXBabDlsYkhObFFEWTZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpJMENpQWdJQ0F2THlCeWFXUmxjajF5YVdSbExuSnBaR1Z5TEFvZ0lDQWdabkpoYldWZlpHbG5JREVLSUNBZ0lHUjFjQW9nSUNBZ1pYaDBjbUZqZENBd0lETXlJQzh2SUc5dUlHVnljbTl5T2lCSmJtUmxlQ0JoWTJObGMzTWdhWE1nYjNWMElHOW1JR0p2ZFc1a2N3b2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakl5TlFvZ0lDQWdMeThnWkhKcGRtVnlQWEpwWkdVdVpISnBkbVZ5TEFvZ0lDQWdaR2xuSURFS0lDQWdJR1Y0ZEhKaFkzUWdNeklnTXpJZ0x5OGdiMjRnWlhKeWIzSTZJRWx1WkdWNElHRmpZMlZ6Y3lCcGN5QnZkWFFnYjJZZ1ltOTFibVJ6Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1qSTJDaUFnSUNBdkx5QmhiVzkxYm5ROWNtbGtaUzVoYlc5MWJuUXNDaUFnSUNCMWJtTnZkbVZ5SURJS0lDQWdJR1Y0ZEhKaFkzUWdOalFnT0NBdkx5QnZiaUJsY25KdmNqb2dTVzVrWlhnZ1lXTmpaWE56SUdseklHOTFkQ0J2WmlCaWIzVnVaSE1LSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU1qZ0tJQ0FnSUM4dklISnZkVzVrUFdGeVl6UXVWVWx1ZERZMEtFZHNiMkpoYkM1eWIzVnVaQ2tzQ2lBZ0lDQm5iRzlpWVd3Z1VtOTFibVFLSUNBZ0lHbDBiMklLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU1qTXRNakk1Q2lBZ0lDQXZMeUJ6Wld4bUxuSnBaR1Z6VzJ0bGVWMGdQU0JTYVdSbFUzUmhkR1VvQ2lBZ0lDQXZMeUFnSUNBZ2NtbGtaWEk5Y21sa1pTNXlhV1JsY2l3S0lDQWdJQzh2SUNBZ0lDQmtjbWwyWlhJOWNtbGtaUzVrY21sMlpYSXNDaUFnSUNBdkx5QWdJQ0FnWVcxdmRXNTBQWEpwWkdVdVlXMXZkVzUwTEFvZ0lDQWdMeThnSUNBZ0lITjBZWFIxY3oxaGNtTTBMbFZKYm5RNEtGTlVRVlJWVTE5RVNWTlFWVlJGUkNrc0NpQWdJQ0F2THlBZ0lDQWdjbTkxYm1ROVlYSmpOQzVWU1c1ME5qUW9SMnh2WW1Gc0xuSnZkVzVrS1N3S0lDQWdJQzh2SUNrS0lDQWdJSFZ1WTI5MlpYSWdNd29nSUNBZ1pHbG5JRE1LSUNBZ0lHTnZibU5oZEFvZ0lDQWdaR2xuSURJS0lDQWdJR052Ym1OaGRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakl5TndvZ0lDQWdMeThnYzNSaGRIVnpQV0Z5WXpRdVZVbHVkRGdvVTFSQlZGVlRYMFJKVTFCVlZFVkVLU3dLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlREF6Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1qSXpMVEl5T1FvZ0lDQWdMeThnYzJWc1ppNXlhV1JsYzF0clpYbGRJRDBnVW1sa1pWTjBZWFJsS0FvZ0lDQWdMeThnSUNBZ0lISnBaR1Z5UFhKcFpHVXVjbWxrWlhJc0NpQWdJQ0F2THlBZ0lDQWdaSEpwZG1WeVBYSnBaR1V1WkhKcGRtVnlMQW9nSUNBZ0x5OGdJQ0FnSUdGdGIzVnVkRDF5YVdSbExtRnRiM1Z1ZEN3S0lDQWdJQzh2SUNBZ0lDQnpkR0YwZFhNOVlYSmpOQzVWU1c1ME9DaFRWRUZVVlZOZlJFbFRVRlZVUlVRcExBb2dJQ0FnTHk4Z0lDQWdJSEp2ZFc1a1BXRnlZelF1VlVsdWREWTBLRWRzYjJKaGJDNXliM1Z1WkNrc0NpQWdJQ0F2THlBcENpQWdJQ0JqYjI1allYUUtJQ0FnSUhOM1lYQUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ1puSmhiV1ZmWkdsbklEQUtJQ0FnSUhOM1lYQUtJQ0FnSUdKdmVGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU16RUtJQ0FnSUM4dklHRnlZelF1WlcxcGRDZ2lSR2x6Y0hWMFpXUW9jM1J5YVc1bkxHRmtaSEpsYzNNc1lXUmtjbVZ6Y3l4MWFXNTBOalFwSWl3Z2NtbGtaVjlwWkN3Z2NtbGtaWElzSUhKcFpHVXVaSEpwZG1WeUxDQnlhV1JsTG1GdGIzVnVkQ2tLSUNBZ0lHSjVkR1ZqWHpBZ0x5OGdNSGd3TURSaENpQWdJQ0JtY21GdFpWOWthV2NnTFRJS0lDQWdJR052Ym1OaGRBb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnWm5KaGJXVmZaR2xuSUMweENpQWdJQ0JqYjI1allYUUtJQ0FnSUhCMWMyaGllWFJsY3lBd2VHWXpOV1UyWVRZd0lDOHZJRzFsZEdodlpDQWlSR2x6Y0hWMFpXUW9jM1J5YVc1bkxHRmtaSEpsYzNNc1lXUmtjbVZ6Y3l4MWFXNTBOalFwSWdvZ0lDQWdjM2RoY0FvZ0lDQWdZMjl1WTJGMENpQWdJQ0JzYjJjS0lDQWdJSEpsZEhOMVlnb0tDaTh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTV5YVdSbFgyVnpZM0p2ZHk1amIyNTBjbUZqZEM1U2FXUmxSWE5qY205M0xuSmxjMjlzZG1WZlpHbHpjSFYwWlNoeWFXUmxjam9nWW5sMFpYTXNJSEpwWkdWZmFXUTZJR0o1ZEdWekxDQndZWGxmWkhKcGRtVnlPaUIxYVc1ME5qUXBJQzArSUhadmFXUTZDbkpsYzI5c2RtVmZaR2x6Y0hWMFpUb0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG95TXpNdE1qTTVDaUFnSUNBdkx5QkFZWEpqTkM1aFltbHRaWFJvYjJRS0lDQWdJQzh2SUdSbFppQnlaWE52YkhabFgyUnBjM0IxZEdVb0NpQWdJQ0F2THlBZ0lDQWdjMlZzWml3S0lDQWdJQzh2SUNBZ0lDQnlhV1JsY2pvZ1lYSmpOQzVCWkdSeVpYTnpMQW9nSUNBZ0x5OGdJQ0FnSUhKcFpHVmZhV1E2SUdGeVl6UXVVM1J5YVc1bkxBb2dJQ0FnTHk4Z0lDQWdJSEJoZVY5a2NtbDJaWEk2SUdKdmIyd3NDaUFnSUNBdkx5QXBJQzArSUU1dmJtVTZDaUFnSUNCd2NtOTBieUF6SURBS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3lOREFLSUNBZ0lDOHZJR3RsZVNBOUlHOXdMbk5vWVRJMU5paHlhV1JsY2k1aWVYUmxjeUFySUhKcFpHVmZhV1F1WW5sMFpYTXBDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUTUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE1nb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemFHRXlOVFlLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU5ERUtJQ0FnSUM4dklHRnpjMlZ5ZENCclpYa2dhVzRnYzJWc1ppNXlhV1JsY3l3Z0lsSnBaR1VnWkc5bGN5QnViM1FnWlhocGMzUWlDaUFnSUNCa2RYQUtJQ0FnSUdKdmVGOXNaVzRLSUNBZ0lHSjFjbmtnTVFvZ0lDQWdZWE56WlhKMElDOHZJRkpwWkdVZ1pHOWxjeUJ1YjNRZ1pYaHBjM1FLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU5ETUtJQ0FnSUM4dklISnBaR1VnUFNCelpXeG1MbkpwWkdWelcydGxlVjB1WTI5d2VTZ3BDaUFnSUNCa2RYQUtJQ0FnSUdKdmVGOW5aWFFLSUNBZ0lHRnpjMlZ5ZENBdkx5QmphR1ZqYXlCelpXeG1MbkpwWkdWeklHVnVkSEo1SUdWNGFYTjBjd29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJME5Bb2dJQ0FnTHk4Z1lYTnpaWEowSUZSNGJpNXpaVzVrWlhJZ1BUMGdjMlZzWmk1aFpHMXBiaXdnSWs5dWJIa2dZV1J0YVc0Z1kyRnVJSEpsYzI5c2RtVWdaR2x6Y0hWMFpTSUtJQ0FnSUhSNGJpQlRaVzVrWlhJS0lDQWdJR2x1ZEdOZk1TQXZMeUF3Q2lBZ0lDQmllWFJsWTE4eElDOHZJQ0poWkcxcGJpSUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ2MyVnNaaTVoWkcxcGJpQmxlR2x6ZEhNS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdUMjVzZVNCaFpHMXBiaUJqWVc0Z2NtVnpiMngyWlNCa2FYTndkWFJsQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1qUTFDaUFnSUNBdkx5QmhjM05sY25RZ2NtbGtaUzV6ZEdGMGRYTXVibUYwYVhabElEMDlJRk5VUVZSVlUxOUVTVk5RVlZSRlJDd2dJbEpwWkdVZ2FYTWdibTkwSUdsdUlFUkpVMUJWVkVWRUlITjBZWFIxY3lJS0lDQWdJR1IxY0FvZ0lDQWdjSFZ6YUdsdWRDQTNNaUF2THlBM01nb2dJQ0FnWjJWMFlubDBaUW9nSUNBZ2NIVnphR2x1ZENBeklDOHZJRE1LSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z1VtbGtaU0JwY3lCdWIzUWdhVzRnUkVsVFVGVlVSVVFnYzNSaGRIVnpDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpRM0NpQWdJQ0F2THlCbVlYSmxJRDBnY21sa1pTNWhiVzkxYm5RdWJtRjBhWFpsQ2lBZ0lDQmtkWEFLSUNBZ0lHVjRkSEpoWTNRZ05qUWdPQ0F2THlCdmJpQmxjbkp2Y2pvZ1NXNWtaWGdnWVdOalpYTnpJR2x6SUc5MWRDQnZaaUJpYjNWdVpITUtJQ0FnSUdOdmRtVnlJRElLSUNBZ0lHUjFjQW9nSUNBZ2NIVnphR2x1ZENBMk5DQXZMeUEyTkFvZ0lDQWdaWGgwY21GamRGOTFhVzUwTmpRS0lDQWdJR052ZG1WeUlESUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG95TkRnS0lDQWdJQzh2SUdSeWFYWmxjaUE5SUhKcFpHVXVaSEpwZG1WeUNpQWdJQ0JsZUhSeVlXTjBJRE15SURNeUlDOHZJRzl1SUdWeWNtOXlPaUJKYm1SbGVDQmhZMk5sYzNNZ2FYTWdiM1YwSUc5bUlHSnZkVzVrY3dvZ0lDQWdZMjkyWlhJZ01nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakkxTVFvZ0lDQWdMeThnWkdWc0lITmxiR1l1Y21sa1pYTmJhMlY1WFFvZ0lDQWdZbTk0WDJSbGJBb2dJQ0FnY0c5d0NpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNalV6Q2lBZ0lDQXZMeUJwWmlCd1lYbGZaSEpwZG1WeU9nb2dJQ0FnWm5KaGJXVmZaR2xuSUMweENpQWdJQ0JpZWlCeVpYTnZiSFpsWDJScGMzQjFkR1ZmWld4elpWOWliMlI1UURRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3lOVFFLSUNBZ0lDOHZJR2wwZUc0dVVHRjViV1Z1ZENoeVpXTmxhWFpsY2oxa2NtbDJaWEl1Ym1GMGFYWmxMQ0JoYlc5MWJuUTlabUZ5WlN3Z1ptVmxQVEFwTG5OMVltMXBkQ2dwQ2lBZ0lDQnBkSGh1WDJKbFoybHVDaUFnSUNCcGRIaHVYMlpwWld4a0lFRnRiM1Z1ZEFvZ0lDQWdabkpoYldWZlpHbG5JREVLSUNBZ0lHbDBlRzVmWm1sbGJHUWdVbVZqWldsMlpYSUtJQ0FnSUdsdWRHTmZNQ0F2THlCd1lYa0tJQ0FnSUdsMGVHNWZabWxsYkdRZ1ZIbHdaVVZ1ZFcwS0lDQWdJR2x1ZEdOZk1TQXZMeUF3Q2lBZ0lDQnBkSGh1WDJacFpXeGtJRVpsWlFvZ0lDQWdhWFI0Ymw5emRXSnRhWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OXlhV1JsWDJWelkzSnZkeTlqYjI1MGNtRmpkQzV3ZVRveU5UVUtJQ0FnSUM4dklHbDBlRzR1VUdGNWJXVnVkQ2h5WldObGFYWmxjajF5YVdSbGNpNXVZWFJwZG1Vc0lHRnRiM1Z1ZEQxVlNXNTBOalFvUWs5WVgwMUNVaWtzSUdabFpUMHdLUzV6ZFdKdGFYUW9LUW9nSUNBZ2FYUjRibDlpWldkcGJnb2dJQ0FnYVc1MFl5QTBJQzh2SURRM056QXdDaUFnSUNCcGRIaHVYMlpwWld4a0lFRnRiM1Z1ZEFvZ0lDQWdabkpoYldWZlpHbG5JQzB6Q2lBZ0lDQnBkSGh1WDJacFpXeGtJRkpsWTJWcGRtVnlDaUFnSUNCcGJuUmpYekFnTHk4Z2NHRjVDaUFnSUNCcGRIaHVYMlpwWld4a0lGUjVjR1ZGYm5WdENpQWdJQ0JwYm5Salh6RWdMeThnTUFvZ0lDQWdhWFI0Ymw5bWFXVnNaQ0JHWldVS0lDQWdJR2wwZUc1ZmMzVmliV2wwQ2dweVpYTnZiSFpsWDJScGMzQjFkR1ZmWVdaMFpYSmZhV1pmWld4elpVQTJPZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJMk1Bb2dJQ0FnTHk4Z1lYSmpOQzVsYldsMEtDSlNaWE52YkhabFpDaHpkSEpwYm1jc1lXUmtjbVZ6Y3l4aFpHUnlaWE56TEhWcGJuUTJOQ2tpTENCeWFXUmxYMmxrTENCeWFXUmxjaXdnWkhKcGRtVnlMQ0JoYlc5MWJuUmZZWEpqTkNrS0lDQWdJR0o1ZEdWalh6QWdMeThnTUhnd01EUmhDaUFnSUNCbWNtRnRaVjlrYVdjZ0xUTUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ1puSmhiV1ZmWkdsbklERUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ1puSmhiV1ZmWkdsbklEQUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ1puSmhiV1ZmWkdsbklDMHlDaUFnSUNCamIyNWpZWFFLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlR05rTURZeU5USXdJQzh2SUcxbGRHaHZaQ0FpVW1WemIyeDJaV1FvYzNSeWFXNW5MR0ZrWkhKbGMzTXNZV1JrY21WemN5eDFhVzUwTmpRcElnb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tJQ0FnSUhKbGRITjFZZ29LY21WemIyeDJaVjlrYVhOd2RYUmxYMlZzYzJWZlltOWtlVUEwT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qSTFOd29nSUNBZ0x5OGdjbVZtZFc1a1gyRnRiM1Z1ZENBOUlHWmhjbVVnS3lCVlNXNTBOalFvUWs5WVgwMUNVaWtLSUNBZ0lHbHVkR01nTkNBdkx5QTBOemN3TUFvZ0lDQWdLd29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJMU9Bb2dJQ0FnTHk4Z2FYUjRiaTVRWVhsdFpXNTBLSEpsWTJWcGRtVnlQWEpwWkdWeUxtNWhkR2wyWlN3Z1lXMXZkVzUwUFhKbFpuVnVaRjloYlc5MWJuUXNJR1psWlQwd0tTNXpkV0p0YVhRb0tRb2dJQ0FnYVhSNGJsOWlaV2RwYmdvZ0lDQWdhWFI0Ymw5bWFXVnNaQ0JCYlc5MWJuUUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE13b2dJQ0FnYVhSNGJsOW1hV1ZzWkNCU1pXTmxhWFpsY2dvZ0lDQWdhVzUwWTE4d0lDOHZJSEJoZVFvZ0lDQWdhWFI0Ymw5bWFXVnNaQ0JVZVhCbFJXNTFiUW9nSUNBZ2FXNTBZMTh4SUM4dklEQUtJQ0FnSUdsMGVHNWZabWxsYkdRZ1JtVmxDaUFnSUNCcGRIaHVYM04xWW0xcGRBb2dJQ0FnWWlCeVpYTnZiSFpsWDJScGMzQjFkR1ZmWVdaMFpYSmZhV1pmWld4elpVQTJDZ29LTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TG5KcFpHVmZaWE5qY205M0xtTnZiblJ5WVdOMExsSnBaR1ZGYzJOeWIzY3VjbVZqYkdGcGJWOWhablJsY2w5a2FYTndkWFJsWDNScGJXVnZkWFFvY21sa1pYSTZJR0o1ZEdWekxDQnlhV1JsWDJsa09pQmllWFJsY3lrZ0xUNGdkbTlwWkRvS2NtVmpiR0ZwYlY5aFpuUmxjbDlrYVhOd2RYUmxYM1JwYldWdmRYUTZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpZeUxUSTJOd29nSUNBZ0x5OGdRR0Z5WXpRdVlXSnBiV1YwYUc5a0NpQWdJQ0F2THlCa1pXWWdjbVZqYkdGcGJWOWhablJsY2w5a2FYTndkWFJsWDNScGJXVnZkWFFvQ2lBZ0lDQXZMeUFnSUNBZ2MyVnNaaXdLSUNBZ0lDOHZJQ0FnSUNCeWFXUmxjam9nWVhKak5DNUJaR1J5WlhOekxBb2dJQ0FnTHk4Z0lDQWdJSEpwWkdWZmFXUTZJR0Z5WXpRdVUzUnlhVzVuTEFvZ0lDQWdMeThnS1NBdFBpQk9iMjVsT2dvZ0lDQWdjSEp2ZEc4Z01pQXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpZNENpQWdJQ0F2THlCclpYa2dQU0J2Y0M1emFHRXlOVFlvY21sa1pYSXVZbmwwWlhNZ0t5QnlhV1JsWDJsa0xtSjVkR1Z6S1FvZ0lDQWdabkpoYldWZlpHbG5JQzB5Q2lBZ0lDQm1jbUZ0WlY5a2FXY2dMVEVLSUNBZ0lHTnZibU5oZEFvZ0lDQWdjMmhoTWpVMkNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNalk1Q2lBZ0lDQXZMeUJoYzNObGNuUWdhMlY1SUdsdUlITmxiR1l1Y21sa1pYTXNJQ0pTYVdSbElHUnZaWE1nYm05MElHVjRhWE4wSWdvZ0lDQWdaSFZ3Q2lBZ0lDQmliM2hmYkdWdUNpQWdJQ0JpZFhKNUlERUtJQ0FnSUdGemMyVnlkQ0F2THlCU2FXUmxJR1J2WlhNZ2JtOTBJR1Y0YVhOMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNamN4Q2lBZ0lDQXZMeUJ5YVdSbElEMGdjMlZzWmk1eWFXUmxjMXRyWlhsZExtTnZjSGtvS1FvZ0lDQWdaSFZ3Q2lBZ0lDQmliM2hmWjJWMENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2djMlZzWmk1eWFXUmxjeUJsYm5SeWVTQmxlR2x6ZEhNS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3lOeklLSUNBZ0lDOHZJR0Z6YzJWeWRDQlVlRzR1YzJWdVpHVnlJRDA5SUhKcFpHVnlMbTVoZEdsMlpTd2dJazl1YkhrZ2NtbGtaWElnWTJGdUlISmxZMnhoYVcwZ1lXWjBaWElnWkdsemNIVjBaU0IwYVcxbGIzVjBJZ29nSUNBZ2RIaHVJRk5sYm1SbGNnb2dJQ0FnWm5KaGJXVmZaR2xuSUMweUNpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJRTl1YkhrZ2NtbGtaWElnWTJGdUlISmxZMnhoYVcwZ1lXWjBaWElnWkdsemNIVjBaU0IwYVcxbGIzVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdmNtbGtaVjlsYzJOeWIzY3ZZMjl1ZEhKaFkzUXVjSGs2TWpjekNpQWdJQ0F2THlCaGMzTmxjblFnY21sa1pTNXpkR0YwZFhNdWJtRjBhWFpsSUQwOUlGTlVRVlJWVTE5RVNWTlFWVlJGUkN3Z0lsSnBaR1VnYVhNZ2JtOTBJR2x1SUVSSlUxQlZWRVZFSUhOMFlYUjFjeUlLSUNBZ0lHUjFjQW9nSUNBZ2NIVnphR2x1ZENBM01pQXZMeUEzTWdvZ0lDQWdaMlYwWW5sMFpRb2dJQ0FnY0hWemFHbHVkQ0F6SUM4dklETUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnVW1sa1pTQnBjeUJ1YjNRZ2FXNGdSRWxUVUZWVVJVUWdjM1JoZEhWekNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNamMxQ2lBZ0lDQXZMeUJIYkc5aVlXd3VjbTkxYm1RZ1BqMGdjbWxrWlM1eWIzVnVaQzV1WVhScGRtVWdLeUJ6Wld4bUxtUnBjM0IxZEdWZmRHbHRaVzkxZEY5eWIzVnVaSE1LSUNBZ0lHZHNiMkpoYkNCU2IzVnVaQW9nSUNBZ1pHbG5JREVLSUNBZ0lIQjFjMmhwYm5RZ056TWdMeThnTnpNS0lDQWdJR1Y0ZEhKaFkzUmZkV2x1ZERZMENpQWdJQ0JwYm5Salh6RWdMeThnTUFvZ0lDQWdZbmwwWldOZk15QXZMeUFpWkdsemNIVjBaVjkwYVcxbGIzVjBYM0p2ZFc1a2N5SUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ2MyVnNaaTVrYVhOd2RYUmxYM1JwYldWdmRYUmZjbTkxYm1SeklHVjRhWE4wY3dvZ0lDQWdLd29nSUNBZ1BqMEtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5eWFXUmxYMlZ6WTNKdmR5OWpiMjUwY21GamRDNXdlVG95TnpRdE1qYzJDaUFnSUNBdkx5QmhjM05sY25RZ0tBb2dJQ0FnTHk4Z0lDQWdJRWRzYjJKaGJDNXliM1Z1WkNBK1BTQnlhV1JsTG5KdmRXNWtMbTVoZEdsMlpTQXJJSE5sYkdZdVpHbHpjSFYwWlY5MGFXMWxiM1YwWDNKdmRXNWtjd29nSUNBZ0x5OGdLU3dnSWtScGMzQjFkR1VnZEdsdFpXOTFkQ0JvWVhNZ2JtOTBJR1ZzWVhCelpXUWlDaUFnSUNCaGMzTmxjblFnTHk4Z1JHbHpjSFYwWlNCMGFXMWxiM1YwSUdoaGN5QnViM1FnWld4aGNITmxaQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwzSnBaR1ZmWlhOamNtOTNMMk52Ym5SeVlXTjBMbkI1T2pJM09Bb2dJQ0FnTHk4Z1ptRnlaU0E5SUhKcFpHVXVZVzF2ZFc1MExtNWhkR2wyWlFvZ0lDQWdaSFZ3Q2lBZ0lDQmxlSFJ5WVdOMElEWTBJRGdnTHk4Z2IyNGdaWEp5YjNJNklFbHVaR1Y0SUdGalkyVnpjeUJwY3lCdmRYUWdiMllnWW05MWJtUnpDaUFnSUNCa2FXY2dNUW9nSUNBZ2NIVnphR2x1ZENBMk5DQXZMeUEyTkFvZ0lDQWdaWGgwY21GamRGOTFhVzUwTmpRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTl5YVdSbFgyVnpZM0p2ZHk5amIyNTBjbUZqZEM1d2VUb3lOemtLSUNBZ0lDOHZJR1J5YVhabGNpQTlJSEpwWkdVdVpISnBkbVZ5Q2lBZ0lDQjFibU52ZG1WeUlESUtJQ0FnSUdWNGRISmhZM1FnTXpJZ016SWdMeThnYjI0Z1pYSnliM0k2SUVsdVpHVjRJR0ZqWTJWemN5QnBjeUJ2ZFhRZ2IyWWdZbTkxYm1SekNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12Y21sa1pWOWxjMk55YjNjdlkyOXVkSEpoWTNRdWNIazZNamd4Q2lBZ0lDQXZMeUJ5WldaMWJtUmZZVzF2ZFc1MElEMGdabUZ5WlNBcklGVkpiblEyTkNoQ1QxaGZUVUpTS1FvZ0lDQWdjM2RoY0FvZ0lDQWdhVzUwWXlBMElDOHZJRFEzTnpBd0NpQWdJQ0FyQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZjbWxrWlY5bGMyTnliM2N2WTI5dWRISmhZM1F1Y0hrNk1qZ3pDaUFnSUNBdkx5QmtaV3dnYzJWc1ppNXlhV1JsYzF0clpYbGRDaUFnSUNCMWJtTnZkbVZ5SURNS0lDQWdJR0p2ZUY5a1pXd0tJQ0FnSUhCdmNBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDNKcFpHVmZaWE5qY205M0wyTnZiblJ5WVdOMExuQjVPakk0TlFvZ0lDQWdMeThnYVhSNGJpNVFZWGx0Wlc1MEtISmxZMlZwZG1WeVBYSnBaR1Z5TG01aGRHbDJaU3dnWVcxdmRXNTBQWEpsWm5WdVpGOWhiVzkxYm5Rc0lHWmxaVDB3S1M1emRXSnRhWFFvS1FvZ0lDQWdhWFI0Ymw5aVpXZHBiZ29nSUNBZ2FYUjRibDltYVdWc1pDQkJiVzkxYm5RS0lDQWdJR1p5WVcxbFgyUnBaeUF0TWdvZ0lDQWdhWFI0Ymw5bWFXVnNaQ0JTWldObGFYWmxjZ29nSUNBZ2FXNTBZMTh3SUM4dklIQmhlUW9nSUNBZ2FYUjRibDltYVdWc1pDQlVlWEJsUlc1MWJRb2dJQ0FnYVc1MFkxOHhJQzh2SURBS0lDQWdJR2wwZUc1ZlptbGxiR1FnUm1WbENpQWdJQ0JwZEhodVgzTjFZbTFwZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMM0pwWkdWZlpYTmpjbTkzTDJOdmJuUnlZV04wTG5CNU9qSTROZ29nSUNBZ0x5OGdZWEpqTkM1bGJXbDBLQ0pEWVc1alpXeHNaV1FvYzNSeWFXNW5MR0ZrWkhKbGMzTXNZV1JrY21WemN5eDFhVzUwTmpRcElpd2djbWxrWlY5cFpDd2djbWxrWlhJc0lHUnlhWFpsY2l3Z1lXMXZkVzUwWDJGeVl6UXBDaUFnSUNCaWVYUmxZMTh3SUM4dklEQjRNREEwWVFvZ0lDQWdabkpoYldWZlpHbG5JQzB5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCbWNtRnRaVjlrYVdjZ0xURUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ1lubDBaV01nTkNBdkx5QnRaWFJvYjJRZ0lrTmhibU5sYkd4bFpDaHpkSEpwYm1jc1lXUmtjbVZ6Y3l4aFpHUnlaWE56TEhWcGJuUTJOQ2tpQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR3h2WndvZ0lDQWdjbVYwYzNWaUNnPT0iLCJjbGVhciI6IkkzQnlZV2R0WVNCMlpYSnphVzl1SURFd0NpTndjbUZuYldFZ2RIbHdaWFJ5WVdOcklHWmhiSE5sQ2dvdkx5QmhiR2R2Y0hrdVlYSmpOQzVCVWtNMFEyOXVkSEpoWTNRdVkyeGxZWEpmYzNSaGRHVmZjSEp2WjNKaGJTZ3BJQzArSUhWcGJuUTJORG9LYldGcGJqb0tJQ0FnSUhCMWMyaHBiblFnTVNBdkx5QXhDaUFnSUNCeVpYUjFjbTRLIn0sImJ5dGVDb2RlIjp7ImFwcHJvdmFsIjoiQ2lBRkFRQUNJTlQwQWlZRkFnQktCV0ZrYldsdURuUnBiV1Z2ZFhSZmNtOTFibVJ6Rm1ScGMzQjFkR1ZmZEdsdFpXOTFkRjl5YjNWdVpITUVVSHo4R1RFWVFBQUtLVElEWnlvalp5c2paekViUVFCYmdnd0VsSG4vWXdSNWU2UzJCREJmNlJZRU56V2hEd1R5VHBUTEJJRXd3MlVFdnRCSEpRUkp2NVVlQksvWFVENEVvcE1TWWdSa2pKN0tCR0E2em8wMkdnQ09EQUdBQVdrQlB3RVVBUE1BMGdDeEFKQUFid0JPQUNNQUFpTkRNUmtVUkRFWVJEWWFBVWtWSlJKRU5ob0NTU05aSkFoTEFSVVNSSWdGUVNKRE1Sa1VSREVZUkRZYUFVa1ZKUkpFTmhvQ1NTTlpKQWhMQVJVU1JEWWFBMGtWSWhKRUkxT0lCSlFpUXpFWkZFUXhHRVEyR2dGSkZTVVNSRFlhQWtraldTUUlTd0VWRWtTSUJBRWlRekVaRkVReEdFUTJHZ0ZKRlNVU1JEWWFBa2tqV1NRSVN3RVZFa1NJQTJzaVF6RVpGRVF4R0VRMkdnRkpGU1VTUkRZYUFra2pXU1FJU3dFVkVrU0lBdElpUXpFWkZFUXhHRVEyR2dGSkZTVVNSRFlhQWtraldTUUlTd0VWRWtTSUFsY2lRekVaRkVReEdFUTJHZ0ZKRlNVU1JEWWFBa2tqV1NRSVN3RVZFa1NJQWRzaVF6RVpGRVF4R0VRMkdnRkpGU1VTUkRZYUFra2pXU1FJU3dFVkVrU0lBVkFpUXpFWkZFUXhHRVEyR2dGSkkxa2tDRXNCRlJKRU5ob0NTUlVsRWtReEZpSUpTVGdRSWhKRWlBQ2ZJa014R1JSRU1SaEVOaG9CU1JVbEVrUTJHZ0pKSTFra0NFc0JGUkpFaUFCdGdBUVZIM3gxVEZDd0lrTXhHUlJFTVJoRU5ob0JTUlVpRWtRWHdCeUlBRGtpUXpFWkZFUXhHQlJFTmhvQlNSV0JDQkpFRnpZYUFra1ZnUWdTUkJlSUFBSWlRNG9DQUl2K1JJdi9SQ2t5Q1djcWkvNW5LNHYvWjRtS0FRQXhBRElKRWtTTC96SURFMFFwaS85bmlZb0NBWXYraS85UUFVbTlSUUZFdmtTSmlnTUFNUUJKaS8xUUFVbTlSUUVVUkl2L09CWWlDREVXRWtTTC96Z0hNZ29TUkl2L09BQXhBQkpFaS84NENUSURFa1NML3pnZ01nTVNSREVnTWdNU1JJdi9PQWhKZ2ZTQkNROUVpLzR4QUJORUlRUUpGa3NDaS81UVN3RlFnQUVBVUlBSUFBQUFBQUFBQUFCUVR3Sk12eWhQQWxDTC9sQk1VSXY5VUlBRXNYcnNZVXhRc0ltS0FnQ0wvb3YvVUFGSEFyMUZBVVMrVEVsUEFrU0JTRlVVUkRFQWkvNFNRQUFMTVFDTEFWY2dJQkpCQURraVJJc0JTVmRBQ0VzQmdVQmJUd0pYSUNCTUlRUUlpd0M4U0xHeUNJditzZ2Npc2hBanNnR3pLSXYrVUV4UVRGQ0wvMUFuQkV4UXNJa2pRdi9FaWdJQWkvNkwvMUFCU2IxRkFVUkp2a1F4QUVzQlZ5QWdURXNCRWtSTEFZRklWUlJFU3dGWEFDQkxBbGRBQ0U4RFYwa0lUd0pMQTFCTEFsQ0FBUUZRVEZCUEEweS9LSXYrVUU4Q1VFeFFpLzlRZ0FTbzJsN1pURkN3aVlvQ0FJditpLzlRQVVtOVJRRkVTYjVFTVFCTEFWY2dJRXhMQVJKRVN3R0JTRlVpRWtSTEFWY0FJRThDVjBBSU1nWVdUd0pMQTFCTEFsQ0FBUUpRVEZCUEEweS9LSXYrVUU4Q1VFeFFpLzlRZ0FRU25zd3FURkN3aVlvQ0FJditpLzlRQVVjQ3ZVVUJSTDVNU1U4Q1JERUFpLzRTUklGSVZVa2lFa0FBQjRzQ0pCSkJBRWtpUklzQlNWZEFDRXNCZ1VCYlR3SlhJQ0NMQUx4SXNVeXlDRW15QnlLeUVDT3lBYk94SVFTeUNJditzZ2Npc2hBanNnR3pLSXYrVUV4UVRGQ0wvMUNBQkxjTWpqaE1VTENKSTBML3RJb0NBSXYraS85UUFVbTlSUUZFU2I1RU1RQkxBVmNnSUV4TEFSSkVTd0dCU0ZVa0VrUXlCa3NDZ1VsYkl5cGxSQWdQUkVzQlYwQUlUd0tCUUZ0UEE3eElzYklJU3dHeUJ5S3lFQ095QWJPeElRU3lDSXYrc2djaXNoQWpzZ0d6S0l2K1VFOENVRXhRaS85UWdBU2E4Q25EVEZDd2lZb0NBSXYraS85UUFVY0N2VVVCUkw1TVNVOENSREVBaS80U1JJRklWVWtpRWtBQUU0c0NKQkpFTWdhTEFZRkpXeU1xWlVRSURFU0xBVWxYQUNCTEFWY2dJRThDVjBBSU1nWVdUd05MQTFCTEFsQ0FBUU5RVEZDTEFFeS9LSXYrVUU4Q1VFeFFpLzlRZ0FUelhtcGdURkN3aVlvREFJdjlpLzVRQVVtOVJRRkVTYjVFTVFBaktXVkVFa1JKZ1VoVmdRTVNSRWxYUUFoT0FrbUJRRnRPQWxjZ0lFNEN2RWlMLzBFQU5iR3lDSXNCc2djaXNoQWpzZ0d6c1NFRXNnaUwvYklISXJJUUk3SUJzeWlML1ZDTEFWQ0xBRkNML2xDQUJNMEdKU0JNVUxDSklRUUlzYklJaS8yeUJ5S3lFQ095QWJOQy85V0tBZ0NML292L1VBRkp2VVVCUkVtK1JERUFpLzRTUkVtQlNGV0JBeEpFTWdaTEFZRkpXeU1yWlVRSUQwUkpWMEFJU3dHQlFGdFBBbGNnSUV3aEJBaFBBN3hJc2JJSWkvNnlCeUt5RUNPeUFiTW9pLzVRVEZCTVVJdi9VQ2NFVEZDd2lRPT0iLCJjbGVhciI6IkNvRUJRdz09In0sImNvbXBpbGVySW5mbyI6eyJjb21waWxlciI6InB1eWEiLCJjb21waWxlclZlcnNpb24iOnsibWFqb3IiOjQsIm1pbm9yIjoxMSwicGF0Y2giOjAsImNvbW1pdEhhc2giOm51bGx9fSwiZXZlbnRzIjpbeyJuYW1lIjoiQm9va2VkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQ0IiwiZGVzYyI6bnVsbH1dfSx7Im5hbWUiOiJDYW5jZWxsZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6IlN0YXJ0ZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6IkRyb3BwZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6IkNvbXBsZXRlZCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkNCIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiQ2xhaW1lZCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkNCIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiRGlzcHV0ZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDQiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6IlJlc29sdmVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InN0cmluZyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQ0IiwiZGVzYyI6bnVsbH1dfV0sInRlbXBsYXRlVmFyaWFibGVzIjp7fSwic2NyYXRjaFZhcmlhYmxlcyI6e319";
    }

}

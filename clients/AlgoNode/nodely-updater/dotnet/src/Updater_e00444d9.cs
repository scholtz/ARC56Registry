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

namespace Arc56.Generated.AlgoNode.nodely_updater.Updater_e00444d9
{


    public class UpdaterProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public UpdaterProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
        }

        public class Events
        {
            public class VoteWithdrawnEvent
            {
                public static readonly byte[] Selector = new byte[4] { 180, 115, 177, 1 };
                public const string Signature = "VoteWithdrawn(uint64,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }
                public ulong Field2 { get; set; }

                public static VoteWithdrawnEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new VoteWithdrawnEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is ulong vField2Value) { ret.Field2 = vField2Value; }
                    return ret;

                }

            }

            public class VoteEvent
            {
                public static readonly byte[] Selector = new byte[4] { 23, 29, 239, 11 };
                public const string Signature = "Vote(uint64,uint64,byte[32])";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }
                public ulong Field2 { get; set; }
                public byte[] Field3 { get; set; }

                public static VoteEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new VoteEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is ulong vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is byte[] vField3Value) { ret.Field3 = vField3Value; }
                    return ret;

                }

            }

            public class ReleaseApprovedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 153, 246, 100, 43 };
                public const string Signature = "ReleaseApproved(uint64,byte[32],byte[32])";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }
                public byte[] Field2 { get; set; }
                public byte[] Field3 { get; set; }

                public static ReleaseApprovedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ReleaseApprovedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is byte[] vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is byte[] vField3Value) { ret.Field3 = vField3Value; }
                    return ret;

                }

            }

            public class ReleaseRemovedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 174, 239, 78, 169 };
                public const string Signature = "ReleaseRemoved(uint64,byte[32])";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }
                public byte[] Field2 { get; set; }

                public static ReleaseRemovedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ReleaseRemovedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is byte[] vField2Value) { ret.Field2 = vField2Value; }
                    return ret;

                }

            }

            public class RosterChangedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 191, 233, 4, 160 };
                public const string Signature = "RosterChanged(uint64,byte[32])";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }
                public byte[] Field2 { get; set; }

                public static RosterChangedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new RosterChangedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is byte[] vField2Value) { ret.Field2 = vField2Value; }
                    return ret;

                }

            }

            public class GuardianChangedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 191, 12, 135, 239 };
                public const string Signature = "GuardianChanged(uint64,address)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }

                public static GuardianChangedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new GuardianChangedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    return ret;

                }

            }

            public class PausedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 166, 65, 222, 65 };
                public const string Signature = "Paused(uint64,address)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }
                public Algorand.Address Field2 { get; set; }

                public static PausedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new PausedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is Algorand.Address vField2Value) { ret.Field2 = vField2Value; }
                    return ret;

                }

            }

            public class ResumedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 141, 109, 129, 123 };
                public const string Signature = "Resumed(uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public ulong Field1 { get; set; }

                public static ResumedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ResumedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is ulong vField1Value) { ret.Field1 = vField1Value; }
                    return ret;

                }

            }

            public class GateOpenedEvent
            {
                public static readonly byte[] Selector = new byte[4] { 21, 127, 185, 155 };
                public const string Signature = "GateOpened(address,byte[32],uint64,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public Algorand.Address Field1 { get; set; }
                public byte[] Field2 { get; set; }
                public ulong Field3 { get; set; }
                public ulong Field4 { get; set; }

                public static GateOpenedEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new GateOpenedEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is Algorand.Address vField1Value) { ret.Field1 = vField1Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField2 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vField2.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField2 = vField2.ToValue();
                    if (valueField2 is byte[] vField2Value) { ret.Field2 = vField2Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField3 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField3.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField3 = vField3.ToValue();
                    if (valueField3 is ulong vField3Value) { ret.Field3 = vField3Value; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField4 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vField4.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField4 = vField4.ToValue();
                    if (valueField4 is ulong vField4Value) { ret.Field4 = vField4Value; }
                    return ret;

                }

            }

            public class GateCancelledEvent
            {
                public static readonly byte[] Selector = new byte[4] { 90, 73, 13, 166 };
                public const string Signature = "GateCancelled(address)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public Algorand.Address Field1 { get; set; }

                public static GateCancelledEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new GateCancelledEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is Algorand.Address vField1Value) { ret.Field1 = vField1Value; }
                    return ret;

                }

            }

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="admins"> </param>
        /// <param name="guardian"> </param>
        public async Task Create(Algorand.Address[] admins, Algorand.Address guardian, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 151, 243, 212, 79 };
            var adminsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Address>("address"); adminsAbi.From(admins);
            var guardianAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); guardianAbi.From(guardian);

            var result = await base.CallApp(new List<object> { abiHandle, adminsAbi, guardianAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Create_Transactions(Algorand.Address[] admins, Algorand.Address guardian, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 151, 243, 212, 79 };
            var adminsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Address>("address"); adminsAbi.From(admins);
            var guardianAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); guardianAbi.From(guardian);

            return await base.MakeTransactionList(new List<object> { abiHandle, adminsAbi, guardianAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="sequence"> </param>
        public async Task WithdrawVote(ulong sequence, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 229, 116, 179, 131 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);

            var result = await base.CallApp(new List<object> { abiHandle, sequenceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> WithdrawVote_Transactions(ulong sequence, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 229, 116, 179, 131 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);

            return await base.MakeTransactionList(new List<object> { abiHandle, sequenceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="sequence"> </param>
        /// <param name="target"> </param>
        /// <param name="manifest"> </param>
        public async Task ApproveRelease(ulong sequence, byte[] target, byte[] manifest, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 54, 191, 147, 95 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var targetAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); targetAbi.From(target);
            var manifestAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); manifestAbi.From(manifest);

            var result = await base.CallApp(new List<object> { abiHandle, sequenceAbi, targetAbi, manifestAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> ApproveRelease_Transactions(ulong sequence, byte[] target, byte[] manifest, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 54, 191, 147, 95 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var targetAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); targetAbi.From(target);
            var manifestAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); manifestAbi.From(manifest);

            return await base.MakeTransactionList(new List<object> { abiHandle, sequenceAbi, targetAbi, manifestAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="sequence"> </param>
        /// <param name="target"> </param>
        public async Task RemoveRelease(ulong sequence, byte[] target, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 31, 84, 70, 185 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var targetAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); targetAbi.From(target);

            var result = await base.CallApp(new List<object> { abiHandle, sequenceAbi, targetAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> RemoveRelease_Transactions(ulong sequence, byte[] target, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 31, 84, 70, 185 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var targetAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); targetAbi.From(target);

            return await base.MakeTransactionList(new List<object> { abiHandle, sequenceAbi, targetAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="sequence"> </param>
        /// <param name="admins"> </param>
        public async Task ReplaceAdmins(ulong sequence, Algorand.Address[] admins, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 26, 182, 158, 193 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var adminsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Address>("address"); adminsAbi.From(admins);

            var result = await base.CallApp(new List<object> { abiHandle, sequenceAbi, adminsAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> ReplaceAdmins_Transactions(ulong sequence, Algorand.Address[] admins, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 26, 182, 158, 193 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var adminsAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Address>("address"); adminsAbi.From(admins);

            return await base.MakeTransactionList(new List<object> { abiHandle, sequenceAbi, adminsAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="sequence"> </param>
        /// <param name="guardian"> </param>
        public async Task RotateGuardian(ulong sequence, Algorand.Address guardian, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 33, 96, 22, 122 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var guardianAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); guardianAbi.From(guardian);

            var result = await base.CallApp(new List<object> { abiHandle, sequenceAbi, guardianAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> RotateGuardian_Transactions(ulong sequence, Algorand.Address guardian, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 33, 96, 22, 122 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);
            var guardianAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); guardianAbi.From(guardian);

            return await base.MakeTransactionList(new List<object> { abiHandle, sequenceAbi, guardianAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        public async Task Pause(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 1, 120, 249, 75 };

            var result = await base.CallApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Pause_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 1, 120, 249, 75 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="sequence"> </param>
        public async Task Resume(ulong sequence, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 112, 44, 204, 4 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);

            var result = await base.CallApp(new List<object> { abiHandle, sequenceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Resume_Transactions(ulong sequence, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 112, 44, 204, 4 };
            var sequenceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); sequenceAbi.From(sequence);

            return await base.MakeTransactionList(new List<object> { abiHandle, sequenceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="target"> </param>
        /// <param name="approvalId"> </param>
        /// <param name="consent"> </param>
        /// <param name="until"> </param>
        public async Task Gate(byte[] target, byte[] approvalId, byte[] consent, ulong until, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 42, 223, 202, 68 };
            var targetAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); targetAbi.From(target);
            var approvalIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); approvalIdAbi.From(approvalId);
            var consentAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); consentAbi.From(consent);
            var untilAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); untilAbi.From(until);

            var result = await base.CallApp(new List<object> { abiHandle, targetAbi, approvalIdAbi, consentAbi, untilAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Gate_Transactions(byte[] target, byte[] approvalId, byte[] consent, ulong until, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 42, 223, 202, 68 };
            var targetAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); targetAbi.From(target);
            var approvalIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); approvalIdAbi.From(approvalId);
            var consentAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); consentAbi.From(consent);
            var untilAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); untilAbi.From(until);

            return await base.MakeTransactionList(new List<object> { abiHandle, targetAbi, approvalIdAbi, consentAbi, untilAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        public async Task Cancel(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 49, 242, 106, 155 };

            var result = await base.CallApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Cancel_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 49, 242, 106, 155 };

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiVXBkYXRlciIsImRlc2MiOm51bGwsIm5ldHdvcmtzIjp7fSwic3RydWN0cyI6e30sIk1ldGhvZHMiOlt7Im5hbWUiOiJjcmVhdGUiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYWRkcmVzc1tdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiYWRtaW5zIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZ3VhcmRpYW4iLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbIk5vT3AiXSwiY2FsbCI6W119LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoid2l0aGRyYXdWb3RlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InNlcXVlbmNlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOlt7Im5hbWUiOiJWb3RlV2l0aGRyYXduIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9XX1dLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6ImFwcHJvdmVSZWxlYXNlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InNlcXVlbmNlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJieXRlWzMyXSIsInN0cnVjdCI6bnVsbCwibmFtZSI6InRhcmdldCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJtYW5pZmVzdCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiVm90ZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJieXRlWzMyXSIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiUmVsZWFzZUFwcHJvdmVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJyZW1vdmVSZWxlYXNlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InNlcXVlbmNlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJieXRlWzMyXSIsInN0cnVjdCI6bnVsbCwibmFtZSI6InRhcmdldCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiVm90ZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJieXRlWzMyXSIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiUmVsZWFzZVJlbW92ZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJyZXBsYWNlQWRtaW5zIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InNlcXVlbmNlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzW10iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJhZG1pbnMiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W3sibmFtZSI6IlZvdGUiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDMiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6IlJvc3RlckNoYW5nZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJyb3RhdGVHdWFyZGlhbiIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJzZXF1ZW5jZSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6Imd1YXJkaWFuIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOlt7Im5hbWUiOiJWb3RlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH1dfSx7Im5hbWUiOiJHdWFyZGlhbkNoYW5nZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9XX1dLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6InBhdXNlIiwiZGVzYyI6bnVsbCwiYXJncyI6W10sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOlt7Im5hbWUiOiJQYXVzZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9XX1dLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6InJlc3VtZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJzZXF1ZW5jZSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbeyJuYW1lIjoiVm90ZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJieXRlWzMyXSIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiUmVzdW1lZCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJnYXRlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoidGFyZ2V0IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJieXRlWzMyXSIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImFwcHJvdmFsSWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiY29uc2VudCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoidW50aWwiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W3sibmFtZSI6IkdhdGVPcGVuZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQ0IiwiZGVzYyI6bnVsbH1dfV0sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiY2FuY2VsIiwiZGVzYyI6bnVsbCwiYXJncyI6W10sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOlt7Im5hbWUiOiJHYXRlQ2FuY2VsbGVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfV19XSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fV0sInN0YXRlIjp7InNjaGVtYSI6eyJnbG9iYWwiOnsiaW50cyI6NCwiYnl0ZXMiOjU2fSwibG9jYWwiOnsiaW50cyI6MiwiYnl0ZXMiOjJ9fSwia2V5cyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJsb2NhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwia2V5IjoiIn0sImJveCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwia2V5IjoiIn19LCJtYXBzIjp7Imdsb2JhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwicHJlZml4IjpudWxsfSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImJveCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwicHJlZml4IjpudWxsfX19LCJiYXJlQWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIkNsb3NlT3V0IiwiT3B0SW4iXX0sInNvdXJjZUluZm8iOnsiYXBwcm92YWwiOnsic291cmNlSW5mbyI6W3sicGMiOls3OTJdLCJlcnJvck1lc3NhZ2UiOiJhbHJlYWR5IHBhdXNlZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzQ2OSw1NDgsNjMzLDc3Myw3ODcsODAxLDgxMCw4MzgsODU1LDg2OSw5MjIsOTc3LDEwMTEsMTIyMSwxMjYzLDEzMDAsMTMzOSwxNDA0XSwiZXJyb3JNZXNzYWdlIjoiY2hlY2sgR2xvYmFsU3RhdGUgZXhpc3RzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbOTgxXSwiZXJyb3JNZXNzYWdlIjoiY29uc2VudCBwcmVkYXRlcyByZXN1bWUiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxMTkyXSwiZXJyb3JNZXNzYWdlIjoiZHVwbGljYXRlIGFkbWluIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTEwOF0sImVycm9yTWVzc2FnZSI6ImV4cGVjdGVkIDMgdG8gMTEgb2RkIHNlYXRzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTE2MywxMTg3XSwiZXJyb3JNZXNzYWdlIjoiaW5kZXggYWNjZXNzIGlzIG91dCBvZiBib3VuZHMiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlszNzEsNjc1LDEwODRdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIGFycmF5IGxlbmd0aCBoZWFkZXIiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls5NDddLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIGV4cGlyeSIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzM3OSw2ODRdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC5keW5hbWljX2FycmF5PGFyYzQuc3RhdGljX2FycmF5PGFyYzQudWludDgsIDMyPj4iLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlszODgsNTE3LDUyOCw2MTIsNzM1LDg4OCw4OTYsOTA0XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQuc3RhdGljX2FycmF5PGFyYzQudWludDgsIDMyPiIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzQ2Myw1MDUsNjAwLDY2NSw3MjMsODMzLDkxNl0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBhcmM0LnVpbnQ2NCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzQyNF0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgc2NoZW1hIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTI3OV0sImVycm9yTWVzc2FnZSI6Im1pc3NpbmcgYWRtaW4gc2VhdCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzEyNzBdLCJlcnJvck1lc3NhZ2UiOiJub3QgYSBjdXJyZW50IGFkbWluIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbODQ0XSwiZXJyb3JNZXNzYWdlIjoibm90IHBhdXNlZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzkyNl0sImVycm9yTWVzc2FnZSI6InBhdXNlZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6Wzk3Ml0sImVycm9yTWVzc2FnZSI6InJlbGVhc2UgYXBwcm92YWwgY2hhbmdlZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzU1Ml0sImVycm9yTWVzc2FnZSI6InJlbGVhc2UgdGFibGUgZnVsbCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzQ3MSwxMzA0XSwiZXJyb3JNZXNzYWdlIjoic3RhbGUgZ292ZXJuYW5jZSBzZXF1ZW5jZSIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzMwM10sImVycm9yTWVzc2FnZSI6InVuZXhwZWN0ZWQgbWVtYmVyc2hpcCBhcmd1bWVudHMiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxMjRdLCJlcnJvck1lc3NhZ2UiOiJ1bmV4cGVjdGVkIHJla2V5IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNjE5LDk2NF0sImVycm9yTWVzc2FnZSI6InVua25vd24gcmVsZWFzZSIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzE1NV0sImVycm9yTWVzc2FnZSI6Indyb25nIGFyZ3VtZW50IGNvdW50IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTE3MV0sImVycm9yTWVzc2FnZSI6Inplcm8gYWRtaW4iLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlszOTIsNzQwXSwiZXJyb3JNZXNzYWdlIjoiemVybyBndWFyZGlhbiIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH1dLCJwY09mZnNldE1ldGhvZCI6Im5vbmUifSwiY2xlYXIiOnsic291cmNlSW5mbyI6W10sInBjT2Zmc2V0TWV0aG9kIjoibm9uZSJ9fSwic291cmNlIjp7ImFwcHJvdmFsIjoiSTNCeVlXZHRZU0IyWlhKemFXOXVJREV3Q2lOd2NtRm5iV0VnZEhsd1pYUnlZV05ySUdaaGJITmxDZ292THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02T2xWd1pHRjBaWEl1WVhCd2NtOTJZV3hRY205bmNtRnRLQ2tnTFQ0Z2RXbHVkRFkwT2dwdFlXbHVPZ29nSUNBZ2FXNTBZMkpzYjJOcklEQWdNU0F6TWlBeUNpQWdJQ0JpZVhSbFkySnNiMk5ySUNKamVXTnNaU0lnSW5ObFlYUnpJaUFpYzJWeGRXVnVZMlVpSUNKeVpXeGxZWE5sY3lJZ0luWWlJQ0puZFdGeVpHbGhiaUlnSW1OdmJuTmxiblFpSUNKaElpQXdlREpoWkdaallUUTBJREI0WlRVM05HSXpPRE1nTUhnek5tSm1PVE0xWmlBd2VEQXhOemhtT1RSaUlEQjROekF5WTJOak1EUWdNSGd6TVdZeU5tRTVZaUFpZEdGeVoyVjBJaUFpWVhCd2NtOTJZV3dpSUNKMWJuUnBiQ0lnTUhnd05qZ3hNREVLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCd2RYTm9ZbmwwWlhNZ0lpSUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveU13b2dJQ0FnTHk4Z1lYTnpaWEowS0ZSNGJpNXlaV3RsZVZSdklEMDlQU0JIYkc5aVlXd3VlbVZ5YjBGa1pISmxjM01zSUNkMWJtVjRjR1ZqZEdWa0lISmxhMlY1SnlrS0lDQWdJSFI0YmlCU1pXdGxlVlJ2Q2lBZ0lDQm5iRzlpWVd3Z1dtVnliMEZrWkhKbGMzTUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnZFc1bGVIQmxZM1JsWkNCeVpXdGxlUW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qSTFDaUFnSUNBdkx5QmpiMjV6ZENCdUlEMGdWSGh1TG01MWJVRndjRUZ5WjNNS0lDQWdJSFI0YmlCT2RXMUJjSEJCY21kekNpQWdJQ0JrZFhBS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem95TmdvZ0lDQWdMeThnYVdZZ0tHNGdQaUF3S1NCN0NpQWdJQ0JpZWlCdFlXbHVYMkZtZEdWeVgybG1YMlZzYzJWQU1UVUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveU53b2dJQ0FnTHk4Z1kyOXVjM1FnYzJWc1pXTjBiM0lnUFNCVWVHNHVZWEJ3YkdsallYUnBiMjVCY21kektEQXBDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXdDaUFnSUNCa2RYQUtJQ0FnSUdKMWNua2dOQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qSTRDaUFnSUNBdkx5QnNaWFFnWlhod1pXTjBaV1E2SUhWcGJuUTJOQ0E5SURNZ0x5OGdZM0psWVhSbExDQnlaVzF2ZG1WU1pXeGxZWE5sTENCeVpYQnNZV05sUVdSdGFXNXpMQ0J5YjNSaGRHVkhkV0Z5WkdsaGJnb2dJQ0FnY0hWemFHbHVkQ0F6Q2lBZ0lDQmlkWEo1SURNS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem95T1FvZ0lDQWdMeThnYVdZZ0tITmxiR1ZqZEc5eUxtVnhkV0ZzY3loaGNtTTBMbTFsZEdodlpGTmxiR1ZqZEc5eUtGVndaR0YwWlhJdWNISnZkRzkwZVhCbExtZGhkR1VwS1NrZ1pYaHdaV04wWldRZ1BTQTFDaUFnSUNCaWVYUmxZeUE0SUM4dklHMWxkR2h2WkNBaVoyRjBaU2hpZVhSbFd6TXlYU3hpZVhSbFd6TXlYU3hpZVhSbFd6TXlYU3gxYVc1ME5qUXBkbTlwWkNJS0lDQWdJRDA5Q2lBZ0lDQmllaUJ0WVdsdVgyVnNjMlZmWW05a2VVQXpDaUFnSUNCd2RYTm9hVzUwSURVS0lDQWdJR0oxY25rZ01nb0tiV0ZwYmw5aFpuUmxjbDlwWmw5bGJITmxRREUwT2dvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPak0xQ2lBZ0lDQXZMeUJoYzNObGNuUW9iaUE5UFQwZ1pYaHdaV04wWldRc0lDZDNjbTl1WnlCaGNtZDFiV1Z1ZENCamIzVnVkQ2NwQ2lBZ0lDQmtkWEFLSUNBZ0lHUnBaeUF5Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklIZHliMjVuSUdGeVozVnRaVzUwSUdOdmRXNTBDZ3B0WVdsdVgyRm1kR1Z5WDJsbVgyVnNjMlZBTVRVNkNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRJdE1UTUtJQ0FnSUM4dklFQmpiMjUwY21GamRDaDdJRzVoYldVNklDZFZjR1JoZEdWeUp5d2dZWFp0Vm1WeWMybHZiam9nTVRBc0lITjBZWFJsVkc5MFlXeHpPaUI3SUdkc2IySmhiRUo1ZEdWek9pQTFOaXdnWjJ4dlltRnNWV2x1ZEhNNklEUXNJR3h2WTJGc1FubDBaWE02SURJc0lHeHZZMkZzVldsdWRITTZJRElnZlNCOUtRb2dJQ0FnTHk4Z1pYaHdiM0owSUdOc1lYTnpJRlZ3WkdGMFpYSWdaWGgwWlc1a2N5QkRiMjUwY21GamRDQjdDaUFnSUNCMGVHNGdUblZ0UVhCd1FYSm5jd29nSUNBZ1lub2diV0ZwYmw5dFpXMWlaWEp6YUdsd1FETXhDaUFnSUNCMGVHNGdUMjVEYjIxd2JHVjBhVzl1Q2lBZ0lDQWhDaUFnSUNCaGMzTmxjblFLSUNBZ0lIUjRiaUJCY0hCc2FXTmhkR2x2YmtsRUNpQWdJQ0JpZWlCdFlXbHVYMk55WldGMFpWOU9iMDl3UURJNENpQWdJQ0JpZVhSbFl5QTVJQzh2SUcxbGRHaHZaQ0FpZDJsMGFHUnlZWGRXYjNSbEtIVnBiblEyTkNsMmIybGtJZ29nSUNBZ1lubDBaV01nTVRBZ0x5OGdiV1YwYUc5a0lDSmhjSEJ5YjNabFVtVnNaV0Z6WlNoMWFXNTBOalFzWW5sMFpWc3pNbDBzWW5sMFpWc3pNbDBwZG05cFpDSUtJQ0FnSUhCMWMyaGllWFJsYzNNZ01IZ3haalUwTkRaaU9TQXdlREZoWWpZNVpXTXhJREI0TWpFMk1ERTJOMkVnTHk4Z2JXVjBhRzlrSUNKeVpXMXZkbVZTWld4bFlYTmxLSFZwYm5RMk5DeGllWFJsV3pNeVhTbDJiMmxrSWl3Z2JXVjBhRzlrSUNKeVpYQnNZV05sUVdSdGFXNXpLSFZwYm5RMk5DeGhaR1J5WlhOelcxMHBkbTlwWkNJc0lHMWxkR2h2WkNBaWNtOTBZWFJsUjNWaGNtUnBZVzRvZFdsdWREWTBMR0ZrWkhKbGMzTXBkbTlwWkNJS0lDQWdJR0o1ZEdWaklERXhJQzh2SUcxbGRHaHZaQ0FpY0dGMWMyVW9LWFp2YVdRaUNpQWdJQ0JpZVhSbFl5QXhNaUF2THlCdFpYUm9iMlFnSW5KbGMzVnRaU2gxYVc1ME5qUXBkbTlwWkNJS0lDQWdJR0o1ZEdWaklEZ2dMeThnYldWMGFHOWtJQ0puWVhSbEtHSjVkR1ZiTXpKZExHSjVkR1ZiTXpKZExHSjVkR1ZiTXpKZExIVnBiblEyTkNsMmIybGtJZ29nSUNBZ1lubDBaV01nTVRNZ0x5OGdiV1YwYUc5a0lDSmpZVzVqWld3b0tYWnZhV1FpQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF3Q2lBZ0lDQnRZWFJqYUNCdFlXbHVYM2RwZEdoa2NtRjNWbTkwWlY5eWIzVjBaVUF4T1NCdFlXbHVYMkZ3Y0hKdmRtVlNaV3hsWVhObFgzSnZkWFJsUURJd0lHMWhhVzVmY21WdGIzWmxVbVZzWldGelpWOXliM1YwWlVBeU1TQnRZV2x1WDNKbGNHeGhZMlZCWkcxcGJuTmZjbTkxZEdWQU1qSWdiV0ZwYmw5eWIzUmhkR1ZIZFdGeVpHbGhibDl5YjNWMFpVQXlNeUJ0WVdsdVgzQmhkWE5sWDNKdmRYUmxRREkwSUcxaGFXNWZjbVZ6ZFcxbFgzSnZkWFJsUURJMUlHMWhhVzVmWjJGMFpWOXliM1YwWlVBeU5pQnRZV2x1WDJOaGJtTmxiRjl5YjNWMFpVQXlOd29LYldGcGJsOWhablJsY2w5cFpsOWxiSE5sUURNd09nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pNM0NpQWdJQ0F2THlCeVpYUjFjbTRnYzNWd1pYSXVZWEJ3Y205MllXeFFjbTluY21GdEtDa0tJQ0FnSUdWeWNnb0tiV0ZwYmw5allXNWpaV3hmY205MWRHVkFNamM2Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVGc1Q2lBZ0lDQXZMeUJBWVdKcGJXVjBhRzlrS0NrS0lDQWdJR05oYkd4emRXSWdZMkZ1WTJWc0NpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPak0zQ2lBZ0lDQXZMeUJ5WlhSMWNtNGdjM1Z3WlhJdVlYQndjbTkyWVd4UWNtOW5jbUZ0S0NrS0lDQWdJSEpsZEhWeWJnb0tiV0ZwYmw5bllYUmxYM0p2ZFhSbFFESTJPZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRTNOQW9nSUNBZ0x5OGdRR0ZpYVcxbGRHaHZaQ2dwQ2lBZ0lDQmpZV3hzYzNWaUlHZGhkR1VLSUNBZ0lHbHVkR05mTVNBdkx5QXhDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk16Y0tJQ0FnSUM4dklISmxkSFZ5YmlCemRYQmxjaTVoY0hCeWIzWmhiRkJ5YjJkeVlXMG9LUW9nSUNBZ2NtVjBkWEp1Q2dwdFlXbHVYM0psYzNWdFpWOXliM1YwWlVBeU5Ub0tJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE5Ua0tJQ0FnSUM4dklFQmhZbWx0WlhSb2IyUW9LUW9nSUNBZ1kyRnNiSE4xWWlCeVpYTjFiV1VLSUNBZ0lHbHVkR05mTVNBdkx5QXhDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk16Y0tJQ0FnSUM4dklISmxkSFZ5YmlCemRYQmxjaTVoY0hCeWIzWmhiRkJ5YjJkeVlXMG9LUW9nSUNBZ2NtVjBkWEp1Q2dwdFlXbHVYM0JoZFhObFgzSnZkWFJsUURJME9nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFMU1Bb2dJQ0FnTHk4Z1FHRmlhVzFsZEdodlpDZ3BDaUFnSUNCallXeHNjM1ZpSUhCaGRYTmxDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pNM0NpQWdJQ0F2THlCeVpYUjFjbTRnYzNWd1pYSXVZWEJ3Y205MllXeFFjbTluY21GdEtDa0tJQ0FnSUhKbGRIVnliZ29LYldGcGJsOXliM1JoZEdWSGRXRnlaR2xoYmw5eWIzVjBaVUF5TXpvS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TkRFS0lDQWdJQzh2SUVCaFltbHRaWFJvYjJRb0tRb2dJQ0FnWTJGc2JITjFZaUJ5YjNSaGRHVkhkV0Z5WkdsaGJnb2dJQ0FnYVc1MFkxOHhJQzh2SURFS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem96TndvZ0lDQWdMeThnY21WMGRYSnVJSE4xY0dWeUxtRndjSEp2ZG1Gc1VISnZaM0poYlNncENpQWdJQ0J5WlhSMWNtNEtDbTFoYVc1ZmNtVndiR0ZqWlVGa2JXbHVjMTl5YjNWMFpVQXlNam9LSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hNek1LSUNBZ0lDOHZJRUJoWW1sdFpYUm9iMlFvS1FvZ0lDQWdZMkZzYkhOMVlpQnlaWEJzWVdObFFXUnRhVzV6Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qTTNDaUFnSUNBdkx5QnlaWFIxY200Z2MzVndaWEl1WVhCd2NtOTJZV3hRY205bmNtRnRLQ2tLSUNBZ0lISmxkSFZ5YmdvS2JXRnBibDl5WlcxdmRtVlNaV3hsWVhObFgzSnZkWFJsUURJeE9nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFeU1nb2dJQ0FnTHk4Z1FHRmlhVzFsZEdodlpDZ3BDaUFnSUNCallXeHNjM1ZpSUhKbGJXOTJaVkpsYkdWaGMyVUtJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TXpjS0lDQWdJQzh2SUhKbGRIVnliaUJ6ZFhCbGNpNWhjSEJ5YjNaaGJGQnliMmR5WVcwb0tRb2dJQ0FnY21WMGRYSnVDZ3B0WVdsdVgyRndjSEp2ZG1WU1pXeGxZWE5sWDNKdmRYUmxRREl3T2dvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPakV3T1FvZ0lDQWdMeThnUUdGaWFXMWxkR2h2WkNncENpQWdJQ0JqWVd4c2MzVmlJR0Z3Y0hKdmRtVlNaV3hsWVhObENpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPak0zQ2lBZ0lDQXZMeUJ5WlhSMWNtNGdjM1Z3WlhJdVlYQndjbTkyWVd4UWNtOW5jbUZ0S0NrS0lDQWdJSEpsZEhWeWJnb0tiV0ZwYmw5M2FYUm9aSEpoZDFadmRHVmZjbTkxZEdWQU1UazZDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UQXhDaUFnSUNBdkx5QkFZV0pwYldWMGFHOWtLQ2tLSUNBZ0lHTmhiR3h6ZFdJZ2QybDBhR1J5WVhkV2IzUmxDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pNM0NpQWdJQ0F2THlCeVpYUjFjbTRnYzNWd1pYSXVZWEJ3Y205MllXeFFjbTluY21GdEtDa0tJQ0FnSUhKbGRIVnliZ29LYldGcGJsOWpjbVZoZEdWZlRtOVBjRUF5T0RvS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TWkweE13b2dJQ0FnTHk4Z1FHTnZiblJ5WVdOMEtIc2dibUZ0WlRvZ0oxVndaR0YwWlhJbkxDQmhkbTFXWlhKemFXOXVPaUF4TUN3Z2MzUmhkR1ZVYjNSaGJITTZJSHNnWjJ4dlltRnNRbmwwWlhNNklEVTJMQ0JuYkc5aVlXeFZhVzUwY3pvZ05Dd2diRzlqWVd4Q2VYUmxjem9nTWl3Z2JHOWpZV3hWYVc1MGN6b2dNaUI5SUgwcENpQWdJQ0F2THlCbGVIQnZjblFnWTJ4aGMzTWdWWEJrWVhSbGNpQmxlSFJsYm1SeklFTnZiblJ5WVdOMElIc0tJQ0FnSUhCMWMyaGllWFJsY3lBd2VEazNaak5rTkRSbUlDOHZJRzFsZEdodlpDQWlZM0psWVhSbEtHRmtaSEpsYzNOYlhTeGhaR1J5WlhOektYWnZhV1FpQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF3Q2lBZ0lDQnRZWFJqYUNCdFlXbHVYMk55WldGMFpWOXliM1YwWlVBeU9Rb2dJQ0FnWWlCdFlXbHVYMkZtZEdWeVgybG1YMlZzYzJWQU16QUtDbTFoYVc1ZlkzSmxZWFJsWDNKdmRYUmxRREk1T2dvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPalF3Q2lBZ0lDQXZMeUJBWVdKcGJXVjBhRzlrS0hzZ2IyNURjbVZoZEdVNklDZHlaWEYxYVhKbEp5QjlLUW9nSUNBZ1kyRnNiSE4xWWlCamNtVmhkR1VLSUNBZ0lHbHVkR05mTVNBdkx5QXhDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk16Y0tJQ0FnSUM4dklISmxkSFZ5YmlCemRYQmxjaTVoY0hCeWIzWmhiRkJ5YjJkeVlXMG9LUW9nSUNBZ2NtVjBkWEp1Q2dwdFlXbHVYMjFsYldKbGNuTm9hWEJBTXpFNkNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRZNUNpQWdJQ0F2THlCQVltRnlaVzFsZEdodlpDaDdJR0ZzYkc5M1FXTjBhVzl1Y3pvZ1d5ZFBjSFJKYmljc0lDZERiRzl6WlU5MWRDZGRJSDBwQ2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ2RIaHVJRTl1UTI5dGNHeGxkR2x2YmdvZ0lDQWdjMmhzQ2lBZ0lDQndkWE5vYVc1MElEWUtJQ0FnSUNZS0lDQWdJSFI0YmlCQmNIQnNhV05oZEdsdmJrbEVDaUFnSUNBbUpnb2dJQ0FnWVhOelpYSjBDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UY3hDaUFnSUNBdkx5QmhjM05sY25Rb1ZIaHVMbTUxYlVGd2NFRnlaM01nUFQwOUlEQXNJQ2QxYm1WNGNHVmpkR1ZrSUcxbGJXSmxjbk5vYVhBZ1lYSm5kVzFsYm5Sekp5a0tJQ0FnSUhSNGJpQk9kVzFCY0hCQmNtZHpDaUFnSUNBaENpQWdJQ0JoYzNObGNuUWdMeThnZFc1bGVIQmxZM1JsWkNCdFpXMWlaWEp6YUdsd0lHRnlaM1Z0Wlc1MGN3b2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFMk9Rb2dJQ0FnTHk4Z1FHSmhjbVZ0WlhSb2IyUW9leUJoYkd4dmQwRmpkR2x2Ym5NNklGc25UM0IwU1c0bkxDQW5RMnh2YzJWUGRYUW5YU0I5S1FvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3pOd29nSUNBZ0x5OGdjbVYwZFhKdUlITjFjR1Z5TG1Gd2NISnZkbUZzVUhKdlozSmhiU2dwQ2lBZ0lDQnlaWFIxY200S0NtMWhhVzVmWld4elpWOWliMlI1UURNNkNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TXpBS0lDQWdJQzh2SUdWc2MyVWdhV1lnS0hObGJHVmpkRzl5TG1WeGRXRnNjeWhoY21NMExtMWxkR2h2WkZObGJHVmpkRzl5S0ZWd1pHRjBaWEl1Y0hKdmRHOTBlWEJsTG1Gd2NISnZkbVZTWld4bFlYTmxLU2twSUdWNGNHVmpkR1ZrSUQwZ05Bb2dJQ0FnWkdsbklESUtJQ0FnSUdKNWRHVmpJREV3SUM4dklHMWxkR2h2WkNBaVlYQndjbTkyWlZKbGJHVmhjMlVvZFdsdWREWTBMR0o1ZEdWYk16SmRMR0o1ZEdWYk16SmRLWFp2YVdRaUNpQWdJQ0E5UFFvZ0lDQWdZbm9nYldGcGJsOWxiSE5sWDJKdlpIbEFOUW9nSUNBZ2NIVnphR2x1ZENBMENpQWdJQ0JpZFhKNUlESUtJQ0FnSUdJZ2JXRnBibDloWm5SbGNsOXBabDlsYkhObFFERTBDZ3B0WVdsdVgyVnNjMlZmWW05a2VVQTFPZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qTXhDaUFnSUNBdkx5QmxiSE5sSUdsbUlDaHpaV3hsWTNSdmNpNWxjWFZoYkhNb1lYSmpOQzV0WlhSb2IyUlRaV3hsWTNSdmNpaFZjR1JoZEdWeUxuQnliM1J2ZEhsd1pTNXlaWE4xYldVcEtTQjhmQW9nSUNBZ1pHbG5JRElLSUNBZ0lHSjVkR1ZqSURFeUlDOHZJRzFsZEdodlpDQWljbVZ6ZFcxbEtIVnBiblEyTkNsMmIybGtJZ29nSUNBZ1BUMEtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvek1TMHpNZ29nSUNBZ0x5OGdaV3h6WlNCcFppQW9jMlZzWldOMGIzSXVaWEYxWVd4ektHRnlZelF1YldWMGFHOWtVMlZzWldOMGIzSW9WWEJrWVhSbGNpNXdjbTkwYjNSNWNHVXVjbVZ6ZFcxbEtTa2dmSHdLSUNBZ0lDOHZJQ0FnSUNBZ0lDQWdJSE5sYkdWamRHOXlMbVZ4ZFdGc2N5aGhjbU0wTG0xbGRHaHZaRk5sYkdWamRHOXlLRlZ3WkdGMFpYSXVjSEp2ZEc5MGVYQmxMbmRwZEdoa2NtRjNWbTkwWlNrcEtTQmxlSEJsWTNSbFpDQTlJRElLSUNBZ0lHSnVlaUJ0WVdsdVgybG1YMkp2WkhsQU53b2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pNeUNpQWdJQ0F2THlCelpXeGxZM1J2Y2k1bGNYVmhiSE1vWVhKak5DNXRaWFJvYjJSVFpXeGxZM1J2Y2loVmNHUmhkR1Z5TG5CeWIzUnZkSGx3WlM1M2FYUm9aSEpoZDFadmRHVXBLU2tnWlhod1pXTjBaV1FnUFNBeUNpQWdJQ0JrYVdjZ01nb2dJQ0FnWW5sMFpXTWdPU0F2THlCdFpYUm9iMlFnSW5kcGRHaGtjbUYzVm05MFpTaDFhVzUwTmpRcGRtOXBaQ0lLSUNBZ0lEMDlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk16RXRNeklLSUNBZ0lDOHZJR1ZzYzJVZ2FXWWdLSE5sYkdWamRHOXlMbVZ4ZFdGc2N5aGhjbU0wTG0xbGRHaHZaRk5sYkdWamRHOXlLRlZ3WkdGMFpYSXVjSEp2ZEc5MGVYQmxMbkpsYzNWdFpTa3BJSHg4Q2lBZ0lDQXZMeUFnSUNBZ0lDQWdJQ0J6Wld4bFkzUnZjaTVsY1hWaGJITW9ZWEpqTkM1dFpYUm9iMlJUWld4bFkzUnZjaWhWY0dSaGRHVnlMbkJ5YjNSdmRIbHdaUzUzYVhSb1pISmhkMVp2ZEdVcEtTa2daWGh3WldOMFpXUWdQU0F5Q2lBZ0lDQmllaUJ0WVdsdVgyVnNjMlZmWW05a2VVQTRDZ3B0WVdsdVgybG1YMkp2WkhsQU56b0tJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvek1nb2dJQ0FnTHk4Z2MyVnNaV04wYjNJdVpYRjFZV3h6S0dGeVl6UXViV1YwYUc5a1UyVnNaV04wYjNJb1ZYQmtZWFJsY2k1d2NtOTBiM1I1Y0dVdWQybDBhR1J5WVhkV2IzUmxLU2twSUdWNGNHVmpkR1ZrSUQwZ01nb2dJQ0FnYVc1MFkxOHpJQzh2SURJS0lDQWdJR0oxY25rZ01nb2dJQ0FnWWlCdFlXbHVYMkZtZEdWeVgybG1YMlZzYzJWQU1UUUtDbTFoYVc1ZlpXeHpaVjlpYjJSNVFEZzZDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk16TUtJQ0FnSUM4dklHVnNjMlVnYVdZZ0tITmxiR1ZqZEc5eUxtVnhkV0ZzY3loaGNtTTBMbTFsZEdodlpGTmxiR1ZqZEc5eUtGVndaR0YwWlhJdWNISnZkRzkwZVhCbExuQmhkWE5sS1NrZ2ZId0tJQ0FnSUdScFp5QXlDaUFnSUNCaWVYUmxZeUF4TVNBdkx5QnRaWFJvYjJRZ0luQmhkWE5sS0NsMmIybGtJZ29nSUNBZ1BUMEtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvek15MHpOQW9nSUNBZ0x5OGdaV3h6WlNCcFppQW9jMlZzWldOMGIzSXVaWEYxWVd4ektHRnlZelF1YldWMGFHOWtVMlZzWldOMGIzSW9WWEJrWVhSbGNpNXdjbTkwYjNSNWNHVXVjR0YxYzJVcEtTQjhmQW9nSUNBZ0x5OGdJQ0FnSUNBZ0lDQWdjMlZzWldOMGIzSXVaWEYxWVd4ektHRnlZelF1YldWMGFHOWtVMlZzWldOMGIzSW9WWEJrWVhSbGNpNXdjbTkwYjNSNWNHVXVZMkZ1WTJWc0tTa3BJR1Y0Y0dWamRHVmtJRDBnTVFvZ0lDQWdZbTU2SUcxaGFXNWZhV1pmWW05a2VVQXhNQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qTTBDaUFnSUNBdkx5QnpaV3hsWTNSdmNpNWxjWFZoYkhNb1lYSmpOQzV0WlhSb2IyUlRaV3hsWTNSdmNpaFZjR1JoZEdWeUxuQnliM1J2ZEhsd1pTNWpZVzVqWld3cEtTa2daWGh3WldOMFpXUWdQU0F4Q2lBZ0lDQmthV2NnTWdvZ0lDQWdZbmwwWldNZ01UTWdMeThnYldWMGFHOWtJQ0pqWVc1alpXd29LWFp2YVdRaUNpQWdJQ0E5UFFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPak16TFRNMENpQWdJQ0F2THlCbGJITmxJR2xtSUNoelpXeGxZM1J2Y2k1bGNYVmhiSE1vWVhKak5DNXRaWFJvYjJSVFpXeGxZM1J2Y2loVmNHUmhkR1Z5TG5CeWIzUnZkSGx3WlM1d1lYVnpaU2twSUh4OENpQWdJQ0F2THlBZ0lDQWdJQ0FnSUNCelpXeGxZM1J2Y2k1bGNYVmhiSE1vWVhKak5DNXRaWFJvYjJSVFpXeGxZM1J2Y2loVmNHUmhkR1Z5TG5CeWIzUnZkSGx3WlM1allXNWpaV3dwS1NrZ1pYaHdaV04wWldRZ1BTQXhDaUFnSUNCaWVpQnRZV2x1WDJGbWRHVnlYMmxtWDJWc2MyVkFNVFFLQ20xaGFXNWZhV1pmWW05a2VVQXhNRG9LSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3pOQW9nSUNBZ0x5OGdjMlZzWldOMGIzSXVaWEYxWVd4ektHRnlZelF1YldWMGFHOWtVMlZzWldOMGIzSW9WWEJrWVhSbGNpNXdjbTkwYjNSNWNHVXVZMkZ1WTJWc0tTa3BJR1Y0Y0dWamRHVmtJRDBnTVFvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lHSjFjbmtnTWdvZ0lDQWdZaUJ0WVdsdVgyRm1kR1Z5WDJsbVgyVnNjMlZBTVRRS0Nnb3ZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZPbFZ3WkdGMFpYSXVZM0psWVhSbFczSnZkWFJwYm1kZEtDa2dMVDRnZG05cFpEb0tZM0psWVhSbE9nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pRd0NpQWdJQ0F2THlCQVlXSnBiV1YwYUc5a0tIc2diMjVEY21WaGRHVTZJQ2R5WlhGMWFYSmxKeUI5S1FvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3YmlBeUNpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdaWGgwY21GamRGOTFhVzUwTVRZZ0x5OGdiMjRnWlhKeWIzSTZJR2x1ZG1Gc2FXUWdZWEp5WVhrZ2JHVnVaM1JvSUdobFlXUmxjZ29nSUNBZ2FXNTBZMTh5SUM4dklETXlDaUFnSUNBcUNpQWdJQ0JwYm5Salh6TWdMeThnTWdvZ0lDQWdLd29nSUNBZ2MzZGhjQW9nSUNBZ2JHVnVDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMbVI1Ym1GdGFXTmZZWEp5WVhrOFlYSmpOQzV6ZEdGMGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9Dd2dNekkrUGdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTWdvZ0lDQWdaSFZ3YmlBeUNpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1pQXZMeUF6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TkRJS0lDQWdJQzh2SUdGemMyVnlkQ2huZFdGeVpHbGhiaTV1WVhScGRtVWdJVDA5SUVkc2IySmhiQzU2WlhKdlFXUmtjbVZ6Y3l3Z0ozcGxjbThnWjNWaGNtUnBZVzRuS1FvZ0lDQWdaMnh2WW1Gc0lGcGxjbTlCWkdSeVpYTnpDaUFnSUNBaFBRb2dJQ0FnWVhOelpYSjBJQzh2SUhwbGNtOGdaM1ZoY21ScFlXNEtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvME13b2dJQ0FnTHk4Z1lYTnpaWEowS0ZSNGJpNW5iRzlpWVd4T2RXMUNlWFJsVTJ4cFkyVWdQVDA5SURVMklDWW1JRlI0Ymk1bmJHOWlZV3hPZFcxVmFXNTBJRDA5UFNBMElDWW1DaUFnSUNCMGVHNGdSMnh2WW1Gc1RuVnRRbmwwWlZOc2FXTmxDaUFnSUNCd2RYTm9hVzUwSURVMkNpQWdJQ0E5UFFvZ0lDQWdZbm9nWTNKbFlYUmxYMkp2YjJ4ZlptRnNjMlZBTmdvZ0lDQWdkSGh1SUVkc2IySmhiRTUxYlZWcGJuUUtJQ0FnSUhCMWMyaHBiblFnTkFvZ0lDQWdQVDBLSUNBZ0lHSjZJR055WldGMFpWOWliMjlzWDJaaGJITmxRRFlLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzBOQW9nSUNBZ0x5OGdWSGh1TG14dlkyRnNUblZ0UW5sMFpWTnNhV05sSUQwOVBTQXlJQ1ltSUZSNGJpNXNiMk5oYkU1MWJWVnBiblFnUFQwOUlESXNJQ2RwYm5aaGJHbGtJSE5qYUdWdFlTY3BDaUFnSUNCMGVHNGdURzlqWVd4T2RXMUNlWFJsVTJ4cFkyVUtJQ0FnSUdsdWRHTmZNeUF2THlBeUNpQWdJQ0E5UFFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPalF6TFRRMENpQWdJQ0F2THlCaGMzTmxjblFvVkhodUxtZHNiMkpoYkU1MWJVSjVkR1ZUYkdsalpTQTlQVDBnTlRZZ0ppWWdWSGh1TG1kc2IySmhiRTUxYlZWcGJuUWdQVDA5SURRZ0ppWUtJQ0FnSUM4dklDQWdWSGh1TG14dlkyRnNUblZ0UW5sMFpWTnNhV05sSUQwOVBTQXlJQ1ltSUZSNGJpNXNiMk5oYkU1MWJWVnBiblFnUFQwOUlESXNJQ2RwYm5aaGJHbGtJSE5qYUdWdFlTY3BDaUFnSUNCaWVpQmpjbVZoZEdWZlltOXZiRjltWVd4elpVQTJDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk5EUUtJQ0FnSUM4dklGUjRiaTVzYjJOaGJFNTFiVUo1ZEdWVGJHbGpaU0E5UFQwZ01pQW1KaUJVZUc0dWJHOWpZV3hPZFcxVmFXNTBJRDA5UFNBeUxDQW5hVzUyWVd4cFpDQnpZMmhsYldFbktRb2dJQ0FnZEhodUlFeHZZMkZzVG5WdFZXbHVkQW9nSUNBZ2FXNTBZMTh6SUM4dklESUtJQ0FnSUQwOUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TkRNdE5EUUtJQ0FnSUM4dklHRnpjMlZ5ZENoVWVHNHVaMnh2WW1Gc1RuVnRRbmwwWlZOc2FXTmxJRDA5UFNBMU5pQW1KaUJVZUc0dVoyeHZZbUZzVG5WdFZXbHVkQ0E5UFQwZ05DQW1KZ29nSUNBZ0x5OGdJQ0JVZUc0dWJHOWpZV3hPZFcxQ2VYUmxVMnhwWTJVZ1BUMDlJRElnSmlZZ1ZIaHVMbXh2WTJGc1RuVnRWV2x1ZENBOVBUMGdNaXdnSjJsdWRtRnNhV1FnYzJOb1pXMWhKeWtLSUNBZ0lHSjZJR055WldGMFpWOWliMjlzWDJaaGJITmxRRFlLSUNBZ0lHbHVkR05mTVNBdkx5QXhDZ3BqY21WaGRHVmZZbTl2YkY5dFpYSm5aVUEzT2dvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPalF6TFRRMENpQWdJQ0F2THlCaGMzTmxjblFvVkhodUxtZHNiMkpoYkU1MWJVSjVkR1ZUYkdsalpTQTlQVDBnTlRZZ0ppWWdWSGh1TG1kc2IySmhiRTUxYlZWcGJuUWdQVDA5SURRZ0ppWUtJQ0FnSUM4dklDQWdWSGh1TG14dlkyRnNUblZ0UW5sMFpWTnNhV05sSUQwOVBTQXlJQ1ltSUZSNGJpNXNiMk5oYkU1MWJWVnBiblFnUFQwOUlESXNJQ2RwYm5aaGJHbGtJSE5qYUdWdFlTY3BDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCelkyaGxiV0VLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hOUW9nSUNBZ0x5OGdaM1ZoY21ScFlXNGdQU0JIYkc5aVlXeFRkR0YwWlR4aWVYUmxjejRvZXlCclpYazZJQ2RuZFdGeVpHbGhiaWNnZlNrS0lDQWdJR0o1ZEdWaklEVWdMeThnSW1kMVlYSmthV0Z1SWdvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPalExQ2lBZ0lDQXZMeUIwYUdsekxtZDFZWEprYVdGdUxuWmhiSFZsSUQwZ1ozVmhjbVJwWVc0dVlubDBaWE1LSUNBZ0lITjNZWEFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVGtLSUNBZ0lDOHZJR052Ym5ObGJuUWdQU0JIYkc5aVlXeFRkR0YwWlR4aWVYUmxjejRvZXlCclpYazZJQ2RqYjI1elpXNTBKeUI5S1FvZ0lDQWdZbmwwWldNZ05pQXZMeUFpWTI5dWMyVnVkQ0lLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzBOZ29nSUNBZ0x5OGdkR2hwY3k1amIyNXpaVzUwTG5aaGJIVmxJRDBnVkhodUxuUjRTV1FLSUNBZ0lIUjRiaUJVZUVsRUNpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFMENpQWdJQ0F2THlCelpXRjBjeUE5SUVkc2IySmhiRk4wWVhSbFBIVnBiblEyTkQ0b2V5QnJaWGs2SUNkelpXRjBjeWNnZlNrS0lDQWdJR0o1ZEdWalh6RWdMeThnSW5ObFlYUnpJZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qUTNDaUFnSUNBdkx5QjBhR2x6TG5ObFlYUnpMblpoYkhWbElEMGdNQW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UWUtJQ0FnSUM4dklITmxjWFZsYm1ObElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKM05sY1hWbGJtTmxKeUI5S1FvZ0lDQWdZbmwwWldOZk1pQXZMeUFpYzJWeGRXVnVZMlVpQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZORGdLSUNBZ0lDOHZJSFJvYVhNdWMyVnhkV1Z1WTJVdWRtRnNkV1VnUFNBeENpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94T0FvZ0lDQWdMeThnWTNsamJHVWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuWTNsamJHVW5JSDBwQ2lBZ0lDQmllWFJsWTE4d0lDOHZJQ0pqZVdOc1pTSUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvME9Rb2dJQ0FnTHk4Z2RHaHBjeTVqZVdOc1pTNTJZV3gxWlNBOUlEQUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pJd0NpQWdJQ0F2THlCeVpXeGxZWE5sY3lBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZHlaV3hsWVhObGN5Y2dmU2tLSUNBZ0lHSjVkR1ZqWHpNZ0x5OGdJbkpsYkdWaGMyVnpJZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qVXdDaUFnSUNBdkx5QjBhR2x6TG5KbGJHVmhjMlZ6TG5aaGJIVmxJRDBnTUFvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZOVEVLSUNBZ0lDOHZJSFJvYVhNdWMyVjBVbTl6ZEdWeUtHRmtiV2x1Y3lrS0lDQWdJR05oYkd4emRXSWdjMlYwVW05emRHVnlDaUFnSUNCd2IzQUtJQ0FnSUhKbGRITjFZZ29LWTNKbFlYUmxYMkp2YjJ4ZlptRnNjMlZBTmpvS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQmlJR055WldGMFpWOWliMjlzWDIxbGNtZGxRRGNLQ2dvdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk9sVndaR0YwWlhJdWQybDBhR1J5WVhkV2IzUmxXM0p2ZFhScGJtZGRLQ2tnTFQ0Z2RtOXBaRG9LZDJsMGFHUnlZWGRXYjNSbE9nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFd01Rb2dJQ0FnTHk4Z1FHRmlhVzFsZEdodlpDZ3BDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnY0hWemFHbHVkQ0E0Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5WcGJuUTJOQW9nSUNBZ1pIVndDaUFnSUNCaWRHOXBDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UQXpDaUFnSUNBdkx5QmhjM05sY25Rb2MyVnhkV1Z1WTJVZ1BUMDlJSFJvYVhNdWMyVnhkV1Z1WTJVdWRtRnNkV1VzSUNkemRHRnNaU0JuYjNabGNtNWhibU5sSUhObGNYVmxibU5sSnlrS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVFlLSUNBZ0lDOHZJSE5sY1hWbGJtTmxJRDBnUjJ4dlltRnNVM1JoZEdVOGRXbHVkRFkwUGloN0lHdGxlVG9nSjNObGNYVmxibU5sSnlCOUtRb2dJQ0FnWW5sMFpXTmZNaUF2THlBaWMyVnhkV1Z1WTJVaUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRBekNpQWdJQ0F2THlCaGMzTmxjblFvYzJWeGRXVnVZMlVnUFQwOUlIUm9hWE11YzJWeGRXVnVZMlV1ZG1Gc2RXVXNJQ2R6ZEdGc1pTQm5iM1psY201aGJtTmxJSE5sY1hWbGJtTmxKeWtLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2dSMnh2WW1Gc1UzUmhkR1VnWlhocGMzUnpDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUhOMFlXeGxJR2R2ZG1WeWJtRnVZMlVnYzJWeGRXVnVZMlVLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hNRFFLSUNBZ0lDOHZJR052Ym5OMElITmxZWFFnUFNCMGFHbHpMbUZrYldsdVUyVmhkQ2dwQ2lBZ0lDQmpZV3hzYzNWaUlHRmtiV2x1VTJWaGRBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2prS0lDQWdJQzh2SUhKbGRIVnliaUJDZVhSbGN5aHdjbVZtYVhncExtTnZibU5oZENodmNDNXBkRzlpS0hObFlYUXBLUW9nSUNBZ2FYUnZZZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXdOUW9nSUNBZ0x5OGdiM0F1UVhCd1IyeHZZbUZzTG1SbGJHVjBaU2h6WldGMFMyVjVLQ2QySnl3Z2MyVmhkQ2twQ2lBZ0lDQmllWFJsWXlBMElDOHZJQ0oySWdvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPamtLSUNBZ0lDOHZJSEpsZEhWeWJpQkNlWFJsY3lod2NtVm1hWGdwTG1OdmJtTmhkQ2h2Y0M1cGRHOWlLSE5sWVhRcEtRb2dJQ0FnWkdsbklERUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXdOUW9nSUNBZ0x5OGdiM0F1UVhCd1IyeHZZbUZzTG1SbGJHVjBaU2h6WldGMFMyVjVLQ2QySnl3Z2MyVmhkQ2twQ2lBZ0lDQmhjSEJmWjJ4dlltRnNYMlJsYkFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPakV3TmdvZ0lDQWdMeThnWlcxcGRDZ25WbTkwWlZkcGRHaGtjbUYzYmljc0lITmxjWFZsYm1ObExDQnpaV0YwS1FvZ0lDQWdZMjl1WTJGMENpQWdJQ0J3ZFhOb1lubDBaWE1nTUhoaU5EY3pZakV3TVNBdkx5QnRaWFJvYjJRZ0lsWnZkR1ZYYVhSb1pISmhkMjRvZFdsdWREWTBMSFZwYm5RMk5Da2lDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lHeHZad29nSUNBZ2NtVjBjM1ZpQ2dvS0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qcFZjR1JoZEdWeUxtRndjSEp2ZG1WU1pXeGxZWE5sVzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS1lYQndjbTkyWlZKbGJHVmhjMlU2Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVEE1Q2lBZ0lDQXZMeUJBWVdKcGJXVjBhRzlrS0NrS0lDQWdJSEJ5YjNSdklEQWdNQW9nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNUW9nSUNBZ1pIVndiaUF5Q2lBZ0lDQnNaVzRLSUNBZ0lIQjFjMmhwYm5RZ09Bb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNTFhVzUwTmpRS0lDQWdJR0owYjJrS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURJS0lDQWdJR1IxY0FvZ0lDQWdZMjkyWlhJZ01nb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1pQXZMeUF6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBekNpQWdJQ0JrZFhBS0lDQWdJR052ZG1WeUlETUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6SWdMeThnTXpJS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdWMzUmhkR2xqWDJGeWNtRjVQR0Z5WXpRdWRXbHVkRGdzSURNeVBnb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFeE1Rb2dJQ0FnTHk4Z2FXWWdLSFJvYVhNdWJXRnFiM0pwZEhrb2MyVnhkV1Z1WTJVc0lIUmhjbWRsZEM1amIyNWpZWFFvYldGdWFXWmxjM1FwS1NrZ2V3b2dJQ0FnWTI5dVkyRjBDaUFnSUNCallXeHNjM1ZpSUcxaGFtOXlhWFI1Q2lBZ0lDQmllaUJoY0hCeWIzWmxVbVZzWldGelpWOWhablJsY2w5cFpsOWxiSE5sUURVS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TVRJS0lDQWdJQzh2SUdOdmJuTjBJRnNzSUdWNGFYTjBjMTBnUFNCdmNDNUJjSEJIYkc5aVlXd3VaMlYwUlhoQ2VYUmxjeWd3TENCMFlYSm5aWFFwQ2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1puSmhiV1ZmWkdsbklERUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmlkWEo1SURFS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TVRNS0lDQWdJQzh2SUdsbUlDZ2haWGhwYzNSektTQjdDaUFnSUNCaWJub2dZWEJ3Y205MlpWSmxiR1ZoYzJWZllXWjBaWEpmYVdaZlpXeHpaVUEwQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVEUwQ2lBZ0lDQXZMeUJoYzNObGNuUW9kR2hwY3k1eVpXeGxZWE5sY3k1MllXeDFaU0E4SURNeUxDQW5jbVZzWldGelpTQjBZV0pzWlNCbWRXeHNKeWtLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1qQUtJQ0FnSUM4dklISmxiR1ZoYzJWeklEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKM0psYkdWaGMyVnpKeUI5S1FvZ0lDQWdZbmwwWldOZk15QXZMeUFpY21Wc1pXRnpaWE1pQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVEUwQ2lBZ0lDQXZMeUJoYzNObGNuUW9kR2hwY3k1eVpXeGxZWE5sY3k1MllXeDFaU0E4SURNeUxDQW5jbVZzWldGelpTQjBZV0pzWlNCbWRXeHNKeWtLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2dSMnh2WW1Gc1UzUmhkR1VnWlhocGMzUnpDaUFnSUNCa2RYQUtJQ0FnSUdsdWRHTmZNaUF2THlBek1nb2dJQ0FnUEFvZ0lDQWdZWE56WlhKMElDOHZJSEpsYkdWaGMyVWdkR0ZpYkdVZ1puVnNiQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXhOUW9nSUNBZ0x5OGdkR2hwY3k1eVpXeGxZWE5sY3k1MllXeDFaU3NyQ2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ0t3b2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pJd0NpQWdJQ0F2THlCeVpXeGxZWE5sY3lBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZHlaV3hsWVhObGN5Y2dmU2tLSUNBZ0lHSjVkR1ZqWHpNZ0x5OGdJbkpsYkdWaGMyVnpJZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXhOUW9nSUNBZ0x5OGdkR2hwY3k1eVpXeGxZWE5sY3k1MllXeDFaU3NyQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvS1lYQndjbTkyWlZKbGJHVmhjMlZmWVdaMFpYSmZhV1pmWld4elpVQTBPZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXhOd29nSUNBZ0x5OGdiM0F1UVhCd1IyeHZZbUZzTG5CMWRDaDBZWEpuWlhRc0lGUjRiaTUwZUVsa0xtTnZibU5oZENodFlXNXBabVZ6ZENrcENpQWdJQ0IwZUc0Z1ZIaEpSQW9nSUNBZ1puSmhiV1ZmWkdsbklESUtJQ0FnSUdSMWNBb2dJQ0FnWTI5MlpYSWdNZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQm1jbUZ0WlY5a2FXY2dNUW9nSUNBZ1pIVndDaUFnSUNCMWJtTnZkbVZ5SURJS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRFNENpQWdJQ0F2THlCbGJXbDBLQ2RTWld4bFlYTmxRWEJ3Y205MlpXUW5MQ0J6WlhGMVpXNWpaU3dnZEdGeVoyVjBMQ0J0WVc1cFptVnpkQ2tLSUNBZ0lHWnlZVzFsWDJScFp5QXdDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdjSFZ6YUdKNWRHVnpJREI0T1RsbU5qWTBNbUlnTHk4Z2JXVjBhRzlrSUNKU1pXeGxZWE5sUVhCd2NtOTJaV1FvZFdsdWREWTBMR0o1ZEdWYk16SmRMR0o1ZEdWYk16SmRLU0lLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdiRzluQ2dwaGNIQnliM1psVW1Wc1pXRnpaVjloWm5SbGNsOXBabDlsYkhObFFEVTZDaUFnSUNCeVpYUnpkV0lLQ2dvdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk9sVndaR0YwWlhJdWNtVnRiM1psVW1Wc1pXRnpaVnR5YjNWMGFXNW5YU2dwSUMwK0lIWnZhV1E2Q25KbGJXOTJaVkpsYkdWaGMyVTZDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1USXlDaUFnSUNBdkx5QkFZV0pwYldWMGFHOWtLQ2tLSUNBZ0lIQnliM1J2SURBZ01Bb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd2JpQXlDaUFnSUNCc1pXNEtJQ0FnSUhCMWMyaHBiblFnT0FvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1MWFXNTBOalFLSUNBZ0lHSjBiMmtLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJRElLSUNBZ0lHUjFjQW9nSUNBZ1kyOTJaWElnTWdvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTWlBdkx5QXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzV6ZEdGMGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9Dd2dNekkrQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVEkwQ2lBZ0lDQXZMeUJqYjI1emRDQmJMQ0JsZUdsemRITmRJRDBnYjNBdVFYQndSMnh2WW1Gc0xtZGxkRVY0UW5sMFpYTW9NQ3dnZEdGeVoyVjBLUW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdScFp5QXhDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZblZ5ZVNBeENpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRJMUNpQWdJQ0F2THlCaGMzTmxjblFvWlhocGMzUnpMQ0FuZFc1cmJtOTNiaUJ5Wld4bFlYTmxKeWtLSUNBZ0lHRnpjMlZ5ZENBdkx5QjFibXR1YjNkdUlISmxiR1ZoYzJVS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TWpZS0lDQWdJQzh2SUdsbUlDaDBhR2x6TG0xaGFtOXlhWFI1S0hObGNYVmxibU5sTENCMFlYSm5aWFFwS1NCN0NpQWdJQ0JqWVd4c2MzVmlJRzFoYW05eWFYUjVDaUFnSUNCaWVpQnlaVzF2ZG1WU1pXeGxZWE5sWDJGbWRHVnlYMmxtWDJWc2MyVkFNd29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXlOd29nSUNBZ0x5OGdiM0F1UVhCd1IyeHZZbUZzTG1SbGJHVjBaU2gwWVhKblpYUXBDaUFnSUNCbWNtRnRaVjlrYVdjZ01Rb2dJQ0FnWkhWd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDJSbGJBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFeU9Bb2dJQ0FnTHk4Z2RHaHBjeTV5Wld4bFlYTmxjeTUyWVd4MVpTMHRDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pJd0NpQWdJQ0F2THlCeVpXeGxZWE5sY3lBOUlFZHNiMkpoYkZOMFlYUmxQSFZwYm5RMk5ENG9leUJyWlhrNklDZHlaV3hsWVhObGN5Y2dmU2tLSUNBZ0lHSjVkR1ZqWHpNZ0x5OGdJbkpsYkdWaGMyVnpJZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXlPQW9nSUNBZ0x5OGdkR2hwY3k1eVpXeGxZWE5sY3k1MllXeDFaUzB0Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYMmRsZEY5bGVBb2dJQ0FnWVhOelpYSjBJQzh2SUdOb1pXTnJJRWRzYjJKaGJGTjBZWFJsSUdWNGFYTjBjd29nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUMwS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem95TUFvZ0lDQWdMeThnY21Wc1pXRnpaWE1nUFNCSGJHOWlZV3hUZEdGMFpUeDFhVzUwTmpRK0tIc2dhMlY1T2lBbmNtVnNaV0Z6WlhNbklIMHBDaUFnSUNCaWVYUmxZMTh6SUM4dklDSnlaV3hsWVhObGN5SUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE1qZ0tJQ0FnSUM4dklIUm9hWE11Y21Wc1pXRnpaWE11ZG1Gc2RXVXRMUW9nSUNBZ2MzZGhjQW9nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hNamtLSUNBZ0lDOHZJR1Z0YVhRb0oxSmxiR1ZoYzJWU1pXMXZkbVZrSnl3Z2MyVnhkV1Z1WTJVc0lIUmhjbWRsZENrS0lDQWdJR1p5WVcxbFgyUnBaeUF3Q2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSEIxYzJoaWVYUmxjeUF3ZUdGbFpXWTBaV0U1SUM4dklHMWxkR2h2WkNBaVVtVnNaV0Z6WlZKbGJXOTJaV1FvZFdsdWREWTBMR0o1ZEdWYk16SmRLU0lLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdiRzluQ2dweVpXMXZkbVZTWld4bFlYTmxYMkZtZEdWeVgybG1YMlZzYzJWQU16b0tJQ0FnSUhKbGRITjFZZ29LQ2k4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvNlZYQmtZWFJsY2k1eVpYQnNZV05sUVdSdGFXNXpXM0p2ZFhScGJtZGRLQ2tnTFQ0Z2RtOXBaRG9LY21Wd2JHRmpaVUZrYldsdWN6b0tJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE16TUtJQ0FnSUM4dklFQmhZbWx0WlhSb2IyUW9LUW9nSUNBZ2NISnZkRzhnTUNBd0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeENpQWdJQ0JrZFhCdUlESUtJQ0FnSUd4bGJnb2dJQ0FnY0hWemFHbHVkQ0E0Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5WcGJuUTJOQW9nSUNBZ1luUnZhUW9nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNZ29nSUNBZ1pIVndDaUFnSUNCamIzWmxjaUF5Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0JwYm5Salh6SWdMeThnTXpJS0lDQWdJQ29LSUNBZ0lHbHVkR05mTXlBdkx5QXlDaUFnSUNBckNpQWdJQ0JrYVdjZ01Rb2dJQ0FnYkdWdUNpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1ZG1Gc2FXUWdiblZ0WW1WeUlHOW1JR0o1ZEdWeklHWnZjaUJoY21NMExtUjVibUZ0YVdOZllYSnlZWGs4WVhKak5DNXpkR0YwYVdOZllYSnlZWGs4WVhKak5DNTFhVzUwT0N3Z016SStQZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRXpOUW9nSUNBZ0x5OGdhV1lnS0hSb2FYTXViV0ZxYjNKcGRIa29jMlZ4ZFdWdVkyVXNJR0ZrYldsdWN5NWllWFJsY3lrcElIc0tJQ0FnSUdOaGJHeHpkV0lnYldGcWIzSnBkSGtLSUNBZ0lHSjZJSEpsY0d4aFkyVkJaRzFwYm5OZllXWjBaWEpmYVdaZlpXeHpaVUF6Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVE0yQ2lBZ0lDQXZMeUIwYUdsekxuTmxkRkp2YzNSbGNpaGhaRzFwYm5NcENpQWdJQ0JtY21GdFpWOWthV2NnTVFvZ0lDQWdZMkZzYkhOMVlpQnpaWFJTYjNOMFpYSUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE16Y0tJQ0FnSUM4dklHVnRhWFFvSjFKdmMzUmxja05vWVc1blpXUW5MQ0J6WlhGMVpXNWpaU3dnYjNBdWMyaGhNalUyS0dGa2JXbHVjeTVpZVhSbGN5a3BDaUFnSUNCemFHRXlOVFlLSUNBZ0lHWnlZVzFsWDJScFp5QXdDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlR0ptWlRrd05HRXdJQzh2SUcxbGRHaHZaQ0FpVW05emRHVnlRMmhoYm1kbFpDaDFhVzUwTmpRc1lubDBaVnN6TWwwcElnb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tDbkpsY0d4aFkyVkJaRzFwYm5OZllXWjBaWEpmYVdaZlpXeHpaVUF6T2dvZ0lDQWdjbVYwYzNWaUNnb0tMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPanBWY0dSaGRHVnlMbkp2ZEdGMFpVZDFZWEprYVdGdVczSnZkWFJwYm1kZEtDa2dMVDRnZG05cFpEb0tjbTkwWVhSbFIzVmhjbVJwWVc0NkNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRReENpQWdJQ0F2THlCQVlXSnBiV1YwYUc5a0tDa0tJQ0FnSUhCeWIzUnZJREFnTUFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3YmlBeUNpQWdJQ0JzWlc0S0lDQWdJSEIxYzJocGJuUWdPQW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzUxYVc1ME5qUUtJQ0FnSUdKMGIya0tJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklESUtJQ0FnSUdSMWNBb2dJQ0FnWTI5MlpYSWdNZ29nSUNBZ1pIVndDaUFnSUNCc1pXNEtJQ0FnSUdsdWRHTmZNaUF2THlBek1nb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNXpkR0YwYVdOZllYSnlZWGs4WVhKak5DNTFhVzUwT0N3Z016SStDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UUXpDaUFnSUNBdkx5QmhjM05sY25Rb1ozVmhjbVJwWVc0dWJtRjBhWFpsSUNFOVBTQkhiRzlpWVd3dWVtVnliMEZrWkhKbGMzTXNJQ2Q2WlhKdklHZDFZWEprYVdGdUp5a0tJQ0FnSUdSMWNBb2dJQ0FnWjJ4dlltRnNJRnBsY205QlpHUnlaWE56Q2lBZ0lDQWhQUW9nSUNBZ1lYTnpaWEowSUM4dklIcGxjbThnWjNWaGNtUnBZVzRLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hORFFLSUNBZ0lDOHZJR2xtSUNoMGFHbHpMbTFoYW05eWFYUjVLSE5sY1hWbGJtTmxMQ0JuZFdGeVpHbGhiaTVpZVhSbGN5a3BJSHNLSUNBZ0lHTmhiR3h6ZFdJZ2JXRnFiM0pwZEhrS0lDQWdJR0o2SUhKdmRHRjBaVWQxWVhKa2FXRnVYMkZtZEdWeVgybG1YMlZzYzJWQU13b2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFMUNpQWdJQ0F2THlCbmRXRnlaR2xoYmlBOUlFZHNiMkpoYkZOMFlYUmxQR0o1ZEdWelBpaDdJR3RsZVRvZ0oyZDFZWEprYVdGdUp5QjlLUW9nSUNBZ1lubDBaV01nTlNBdkx5QWlaM1ZoY21ScFlXNGlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UUTFDaUFnSUNBdkx5QjBhR2x6TG1kMVlYSmthV0Z1TG5aaGJIVmxJRDBnWjNWaGNtUnBZVzR1WW5sMFpYTUtJQ0FnSUdaeVlXMWxYMlJwWnlBeENpQWdJQ0JrZFhBS0lDQWdJR052ZG1WeUlESUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UUTJDaUFnSUNBdkx5QmxiV2wwS0NkSGRXRnlaR2xoYmtOb1lXNW5aV1FuTENCelpYRjFaVzVqWlN3Z1ozVmhjbVJwWVc0cENpQWdJQ0JtY21GdFpWOWthV2NnTUFvZ0lDQWdjM2RoY0FvZ0lDQWdZMjl1WTJGMENpQWdJQ0J3ZFhOb1lubDBaWE1nTUhoaVpqQmpPRGRsWmlBdkx5QnRaWFJvYjJRZ0lrZDFZWEprYVdGdVEyaGhibWRsWkNoMWFXNTBOalFzWVdSa2NtVnpjeWtpQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR3h2WndvS2NtOTBZWFJsUjNWaGNtUnBZVzVmWVdaMFpYSmZhV1pmWld4elpVQXpPZ29nSUNBZ2NtVjBjM1ZpQ2dvS0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qcFZjR1JoZEdWeUxuQmhkWE5sVzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS2NHRjFjMlU2Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVFV5Q2lBZ0lDQXZMeUJwWmlBb0lYUm9hWE11WjNWaGNtUnBZVzR1ZG1Gc2RXVXVaWEYxWVd4ektGUjRiaTV6Wlc1a1pYSXVZbmwwWlhNcEtTQjBhR2x6TG1Ga2JXbHVVMlZoZENncENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPakUxQ2lBZ0lDQXZMeUJuZFdGeVpHbGhiaUE5SUVkc2IySmhiRk4wWVhSbFBHSjVkR1Z6UGloN0lHdGxlVG9nSjJkMVlYSmthV0Z1SnlCOUtRb2dJQ0FnWW5sMFpXTWdOU0F2THlBaVozVmhjbVJwWVc0aUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRVeUNpQWdJQ0F2THlCcFppQW9JWFJvYVhNdVozVmhjbVJwWVc0dWRtRnNkV1V1WlhGMVlXeHpLRlI0Ymk1elpXNWtaWEl1WW5sMFpYTXBLU0IwYUdsekxtRmtiV2x1VTJWaGRDZ3BDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnZEhodUlGTmxibVJsY2dvZ0lDQWdQVDBLSUNBZ0lHSnVlaUJ3WVhWelpWOWhablJsY2w5cFpsOWxiSE5sUURNS0lDQWdJR05oYkd4emRXSWdZV1J0YVc1VFpXRjBDaUFnSUNCd2IzQUtDbkJoZFhObFgyRm1kR1Z5WDJsbVgyVnNjMlZBTXpvS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TlRNS0lDQWdJQzh2SUdGemMyVnlkQ2gwYUdsekxtTjVZMnhsTG5aaGJIVmxJQ1VnTWlBOVBUMGdNQ3dnSjJGc2NtVmhaSGtnY0dGMWMyVmtKeWtLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UZ0tJQ0FnSUM4dklHTjVZMnhsSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0oyTjVZMnhsSnlCOUtRb2dJQ0FnWW5sMFpXTmZNQ0F2THlBaVkzbGpiR1VpQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVFV6Q2lBZ0lDQXZMeUJoYzNObGNuUW9kR2hwY3k1amVXTnNaUzUyWVd4MVpTQWxJRElnUFQwOUlEQXNJQ2RoYkhKbFlXUjVJSEJoZFhObFpDY3BDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnWkhWd0NpQWdJQ0JwYm5Salh6TWdMeThnTWdvZ0lDQWdKUW9nSUNBZ0lRb2dJQ0FnWVhOelpYSjBJQzh2SUdGc2NtVmhaSGtnY0dGMWMyVmtDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UVTBDaUFnSUNBdkx5QjBhR2x6TG1ONVkyeGxMblpoYkhWbEt5c0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0FyQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVGdLSUNBZ0lDOHZJR041WTJ4bElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMk41WTJ4bEp5QjlLUW9nSUNBZ1lubDBaV05mTUNBdkx5QWlZM2xqYkdVaUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRVMENpQWdJQ0F2THlCMGFHbHpMbU41WTJ4bExuWmhiSFZsS3lzS0lDQWdJSE4zWVhBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRVMUNpQWdJQ0F2THlCMGFHbHpMbk5sY1hWbGJtTmxMblpoYkhWbEt5c0tJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRZS0lDQWdJQzh2SUhObGNYVmxibU5sSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0ozTmxjWFZsYm1ObEp5QjlLUW9nSUNBZ1lubDBaV05mTWlBdkx5QWljMlZ4ZFdWdVkyVWlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UVTFDaUFnSUNBdkx5QjBhR2x6TG5ObGNYVmxibU5sTG5aaGJIVmxLeXNLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2dSMnh2WW1Gc1UzUmhkR1VnWlhocGMzUnpDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb2dJQ0FnS3dvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPakUyQ2lBZ0lDQXZMeUJ6WlhGMVpXNWpaU0E5SUVkc2IySmhiRk4wWVhSbFBIVnBiblEyTkQ0b2V5QnJaWGs2SUNkelpYRjFaVzVqWlNjZ2ZTa0tJQ0FnSUdKNWRHVmpYeklnTHk4Z0luTmxjWFZsYm1ObElnb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFMU5Rb2dJQ0FnTHk4Z2RHaHBjeTV6WlhGMVpXNWpaUzUyWVd4MVpTc3JDaUFnSUNCemQyRndDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRTFOZ29nSUNBZ0x5OGdaVzFwZENnblVHRjFjMlZrSnl3Z2RHaHBjeTVqZVdOc1pTNTJZV3gxWlN3Z1ZIaHVMbk5sYm1SbGNpa0tJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRnS0lDQWdJQzh2SUdONVkyeGxJRDBnUjJ4dlltRnNVM1JoZEdVOGRXbHVkRFkwUGloN0lHdGxlVG9nSjJONVkyeGxKeUI5S1FvZ0lDQWdZbmwwWldOZk1DQXZMeUFpWTNsamJHVWlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UVTJDaUFnSUNBdkx5QmxiV2wwS0NkUVlYVnpaV1FuTENCMGFHbHpMbU41WTJ4bExuWmhiSFZsTENCVWVHNHVjMlZ1WkdWeUtRb2dJQ0FnWVhCd1gyZHNiMkpoYkY5blpYUmZaWGdLSUNBZ0lHRnpjMlZ5ZENBdkx5QmphR1ZqYXlCSGJHOWlZV3hUZEdGMFpTQmxlR2x6ZEhNS0lDQWdJR2wwYjJJS0lDQWdJSFI0YmlCVFpXNWtaWElLSUNBZ0lHTnZibU5oZEFvZ0lDQWdjSFZ6YUdKNWRHVnpJREI0WVRZME1XUmxOREVnTHk4Z2JXVjBhRzlrSUNKUVlYVnpaV1FvZFdsdWREWTBMR0ZrWkhKbGMzTXBJZ29nSUNBZ2MzZGhjQW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnNiMmNLSUNBZ0lISmxkSE4xWWdvS0NpOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzZWWEJrWVhSbGNpNXlaWE4xYldWYmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncHlaWE4xYldVNkNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRVNUNpQWdJQ0F2THlCQVlXSnBiV1YwYUc5a0tDa0tJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklERUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0J3ZFhOb2FXNTBJRGdLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1ZFdsdWREWTBDaUFnSUNCaWRHOXBDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UWXhDaUFnSUNBdkx5QmhjM05sY25Rb2RHaHBjeTVqZVdOc1pTNTJZV3gxWlNBbElESWdQVDA5SURFc0lDZHViM1FnY0dGMWMyVmtKeWtLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UZ0tJQ0FnSUM4dklHTjVZMnhsSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0oyTjVZMnhsSnlCOUtRb2dJQ0FnWW5sMFpXTmZNQ0F2THlBaVkzbGpiR1VpQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVFl4Q2lBZ0lDQXZMeUJoYzNObGNuUW9kR2hwY3k1amVXTnNaUzUyWVd4MVpTQWxJRElnUFQwOUlERXNJQ2R1YjNRZ2NHRjFjMlZrSnlrS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMFgyVjRDaUFnSUNCaGMzTmxjblFnTHk4Z1kyaGxZMnNnUjJ4dlltRnNVM1JoZEdVZ1pYaHBjM1J6Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTXlBdkx5QXlDaUFnSUNBbENpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnViM1FnY0dGMWMyVmtDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UWXlDaUFnSUNBdkx5QnBaaUFvZEdocGN5NXRZV3B2Y21sMGVTaHpaWEYxWlc1alpTd2diM0F1YVhSdllpaDBhR2x6TG1ONVkyeGxMblpoYkhWbEtTa3BJSHNLSUNBZ0lHbDBiMklLSUNBZ0lHTmhiR3h6ZFdJZ2JXRnFiM0pwZEhrS0lDQWdJR0o2SUhKbGMzVnRaVjloWm5SbGNsOXBabDlsYkhObFFETUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE5qTUtJQ0FnSUM4dklIUm9hWE11WTNsamJHVXVkbUZzZFdVckt3b2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94T0FvZ0lDQWdMeThnWTNsamJHVWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuWTNsamJHVW5JSDBwQ2lBZ0lDQmllWFJsWTE4d0lDOHZJQ0pqZVdOc1pTSUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE5qTUtJQ0FnSUM4dklIUm9hWE11WTNsamJHVXVkbUZzZFdVckt3b2dJQ0FnWVhCd1gyZHNiMkpoYkY5blpYUmZaWGdLSUNBZ0lHRnpjMlZ5ZENBdkx5QmphR1ZqYXlCSGJHOWlZV3hUZEdGMFpTQmxlR2x6ZEhNS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQXJDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UZ0tJQ0FnSUM4dklHTjVZMnhsSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0oyTjVZMnhsSnlCOUtRb2dJQ0FnWW5sMFpXTmZNQ0F2THlBaVkzbGpiR1VpQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVFl6Q2lBZ0lDQXZMeUIwYUdsekxtTjVZMnhsTG5aaGJIVmxLeXNLSUNBZ0lITjNZWEFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVGtLSUNBZ0lDOHZJR052Ym5ObGJuUWdQU0JIYkc5aVlXeFRkR0YwWlR4aWVYUmxjejRvZXlCclpYazZJQ2RqYjI1elpXNTBKeUI5S1FvZ0lDQWdZbmwwWldNZ05pQXZMeUFpWTI5dWMyVnVkQ0lLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hOalFLSUNBZ0lDOHZJSFJvYVhNdVkyOXVjMlZ1ZEM1MllXeDFaU0E5SUZSNGJpNTBlRWxrQ2lBZ0lDQjBlRzRnVkhoSlJBb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE5qVUtJQ0FnSUM4dklHVnRhWFFvSjFKbGMzVnRaV1FuTENCMGFHbHpMbU41WTJ4bExuWmhiSFZsS1FvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hPQW9nSUNBZ0x5OGdZM2xqYkdVZ1BTQkhiRzlpWVd4VGRHRjBaVHgxYVc1ME5qUStLSHNnYTJWNU9pQW5ZM2xqYkdVbklIMHBDaUFnSUNCaWVYUmxZMTh3SUM4dklDSmplV05zWlNJS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TmpVS0lDQWdJQzh2SUdWdGFYUW9KMUpsYzNWdFpXUW5MQ0IwYUdsekxtTjVZMnhsTG5aaGJIVmxLUW9nSUNBZ1lYQndYMmRzYjJKaGJGOW5aWFJmWlhnS0lDQWdJR0Z6YzJWeWRDQXZMeUJqYUdWamF5QkhiRzlpWVd4VGRHRjBaU0JsZUdsemRITUtJQ0FnSUdsMGIySUtJQ0FnSUhCMWMyaGllWFJsY3lBd2VEaGtObVE0TVRkaUlDOHZJRzFsZEdodlpDQWlVbVZ6ZFcxbFpDaDFhVzUwTmpRcElnb2dJQ0FnYzNkaGNBb2dJQ0FnWTI5dVkyRjBDaUFnSUNCc2IyY0tDbkpsYzNWdFpWOWhablJsY2w5cFpsOWxiSE5sUURNNkNpQWdJQ0J5WlhSemRXSUtDZ292THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02T2xWd1pHRjBaWEl1WjJGMFpWdHliM1YwYVc1blhTZ3BJQzArSUhadmFXUTZDbWRoZEdVNkNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRjMENpQWdJQ0F2THlCQVlXSnBiV1YwYUc5a0tDa0tJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklERUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6SWdMeThnTXpJS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdWMzUmhkR2xqWDJGeWNtRjVQR0Z5WXpRdWRXbHVkRGdzSURNeVBnb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01nb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1pQXZMeUF6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBekNpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdhVzUwWTE4eUlDOHZJRE15Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5OMFlYUnBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRMQ0F6TWo0S0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURRS0lDQWdJR1IxY0FvZ0lDQWdZMjkyWlhJZ05Bb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJSEIxYzJocGJuUWdPQW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzUxYVc1ME5qUUtJQ0FnSUdKMGIya0tJQ0FnSUdSMWNBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFM05nb2dJQ0FnTHk4Z1lYTnpaWEowS0hSb2FYTXVZM2xqYkdVdWRtRnNkV1VnSlNBeUlEMDlQU0F3TENBbmNHRjFjMlZrSnlrS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVGdLSUNBZ0lDOHZJR041WTJ4bElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMk41WTJ4bEp5QjlLUW9nSUNBZ1lubDBaV05mTUNBdkx5QWlZM2xqYkdVaUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRjMkNpQWdJQ0F2THlCaGMzTmxjblFvZEdocGN5NWplV05zWlM1MllXeDFaU0FsSURJZ1BUMDlJREFzSUNkd1lYVnpaV1FuS1FvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUdGemMyVnlkQ0F2THlCamFHVmpheUJIYkc5aVlXeFRkR0YwWlNCbGVHbHpkSE1LSUNBZ0lHbHVkR05mTXlBdkx5QXlDaUFnSUNBbENpQWdJQ0FoQ2lBZ0lDQmhjM05sY25RZ0x5OGdjR0YxYzJWa0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRjM0NpQWdJQ0F2THlCaGMzTmxjblFvZFc1MGFXd2dQaUJIYkc5aVlXd3VjbTkxYm1RZ0ppWWdkVzUwYVd3Z1BEMGdSMnh2WW1Gc0xuSnZkVzVrSUNzZ016QXdNREFzSUNkcGJuWmhiR2xrSUdWNGNHbHllU2NwQ2lBZ0lDQm5iRzlpWVd3Z1VtOTFibVFLSUNBZ0lENEtJQ0FnSUdKNklHZGhkR1ZmWW05dmJGOW1ZV3h6WlVBMENpQWdJQ0JuYkc5aVlXd2dVbTkxYm1RS0lDQWdJSEIxYzJocGJuUWdNekF3TURBS0lDQWdJQ3NLSUNBZ0lHUnBaeUF4Q2lBZ0lDQStQUW9nSUNBZ1lub2daMkYwWlY5aWIyOXNYMlpoYkhObFFEUUtJQ0FnSUdsdWRHTmZNU0F2THlBeENncG5ZWFJsWDJKdmIyeGZiV1Z5WjJWQU5Ub0tJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE56Y0tJQ0FnSUM4dklHRnpjMlZ5ZENoMWJuUnBiQ0ErSUVkc2IySmhiQzV5YjNWdVpDQW1KaUIxYm5ScGJDQThQU0JIYkc5aVlXd3VjbTkxYm1RZ0t5QXpNREF3TUN3Z0oybHVkbUZzYVdRZ1pYaHdhWEo1SnlrS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJR1Y0Y0dseWVRb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFM09Bb2dJQ0FnTHk4Z1kyOXVjM1FnVzJGd2NISnZkbUZzTENCbGVHbHpkSE5kSUQwZ2IzQXVRWEJ3UjJ4dlltRnNMbWRsZEVWNFFubDBaWE1vTUN3Z2RHRnlaMlYwS1FvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHUnBaeUEwQ2lBZ0lDQmhjSEJmWjJ4dlltRnNYMmRsZEY5bGVBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFM09Rb2dJQ0FnTHk4Z1lYTnpaWEowS0dWNGFYTjBjeUFtSmlCaGNIQnliM1poYkM1c1pXNW5kR2dnUFQwOUlEWTBMQ0FuZFc1cmJtOTNiaUJ5Wld4bFlYTmxKeWtLSUNBZ0lHSjZJR2RoZEdWZlltOXZiRjltWVd4elpVQTRDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnY0hWemFHbHVkQ0EyTkFvZ0lDQWdQVDBLSUNBZ0lHSjZJR2RoZEdWZlltOXZiRjltWVd4elpVQTRDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb0taMkYwWlY5aWIyOXNYMjFsY21kbFFEazZDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UYzVDaUFnSUNBdkx5QmhjM05sY25Rb1pYaHBjM1J6SUNZbUlHRndjSEp2ZG1Gc0xteGxibWQwYUNBOVBUMGdOalFzSUNkMWJtdHViM2R1SUhKbGJHVmhjMlVuS1FvZ0lDQWdZWE56WlhKMElDOHZJSFZ1YTI1dmQyNGdjbVZzWldGelpRb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pFNE1Bb2dJQ0FnTHk4Z1lYTnpaWEowS0c5d0xtVjRkSEpoWTNRb1lYQndjbTkyWVd3c0lEQXNJRE15S1M1bGNYVmhiSE1vWVhCd2NtOTJZV3hKWkNrc0lDZHlaV3hsWVhObElHRndjSEp2ZG1Gc0lHTm9ZVzVuWldRbktRb2dJQ0FnWkhWd0NpQWdJQ0JsZUhSeVlXTjBJREFnTXpJS0lDQWdJSFZ1WTI5MlpYSWdOQW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCeVpXeGxZWE5sSUdGd2NISnZkbUZzSUdOb1lXNW5aV1FLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hPREVLSUNBZ0lDOHZJR0Z6YzJWeWRDaDBhR2x6TG1OdmJuTmxiblF1ZG1Gc2RXVXVaWEYxWVd4ektHTnZibk5sYm5RcExDQW5ZMjl1YzJWdWRDQndjbVZrWVhSbGN5QnlaWE4xYldVbktRb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94T1FvZ0lDQWdMeThnWTI5dWMyVnVkQ0E5SUVkc2IySmhiRk4wWVhSbFBHSjVkR1Z6UGloN0lHdGxlVG9nSjJOdmJuTmxiblFuSUgwcENpQWdJQ0JpZVhSbFl5QTJJQzh2SUNKamIyNXpaVzUwSWdvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPakU0TVFvZ0lDQWdMeThnWVhOelpYSjBLSFJvYVhNdVkyOXVjMlZ1ZEM1MllXeDFaUzVsY1hWaGJITW9ZMjl1YzJWdWRDa3NJQ2RqYjI1elpXNTBJSEJ5WldSaGRHVnpJSEpsYzNWdFpTY3BDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnZFc1amIzWmxjaUF6Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHTnZibk5sYm5RZ2NISmxaR0YwWlhNZ2NtVnpkVzFsQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVGd5Q2lBZ0lDQXZMeUJ2Y0M1QmNIQk1iMk5oYkM1d2RYUW9WSGh1TG5ObGJtUmxjaXdnUW5sMFpYTW9KM1JoY21kbGRDY3BMQ0IwWVhKblpYUXBDaUFnSUNCMGVHNGdVMlZ1WkdWeUNpQWdJQ0JpZVhSbFl5QXhOQ0F2THlBaWRHRnlaMlYwSWdvZ0lDQWdkVzVqYjNabGNpQTBDaUFnSUNCa2RYQUtJQ0FnSUdOdmRtVnlJRFFLSUNBZ0lHRndjRjlzYjJOaGJGOXdkWFFLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6b3hPRE1LSUNBZ0lDOHZJRzl3TGtGd2NFeHZZMkZzTG5CMWRDaFVlRzR1YzJWdVpHVnlMQ0JDZVhSbGN5Z25ZWEJ3Y205MllXd25LU3dnWVhCd2NtOTJZV3dwQ2lBZ0lDQjBlRzRnVTJWdVpHVnlDaUFnSUNCaWVYUmxZeUF4TlNBdkx5QWlZWEJ3Y205MllXd2lDaUFnSUNCMWJtTnZkbVZ5SURJS0lDQWdJR0Z3Y0Y5c2IyTmhiRjl3ZFhRS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94T0RRS0lDQWdJQzh2SUc5d0xrRndjRXh2WTJGc0xuQjFkQ2hVZUc0dWMyVnVaR1Z5TENCQ2VYUmxjeWduZFc1MGFXd25LU3dnZFc1MGFXd3BDaUFnSUNCMGVHNGdVMlZ1WkdWeUNpQWdJQ0JpZVhSbFl5QXhOaUF2THlBaWRXNTBhV3dpQ2lBZ0lDQjFibU52ZG1WeUlETUtJQ0FnSUdGd2NGOXNiMk5oYkY5d2RYUUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE9EVUtJQ0FnSUM4dklHOXdMa0Z3Y0V4dlkyRnNMbkIxZENoVWVHNHVjMlZ1WkdWeUxDQkNlWFJsY3lnblkzbGpiR1VuS1N3Z2RHaHBjeTVqZVdOc1pTNTJZV3gxWlNrS0lDQWdJSFI0YmlCVFpXNWtaWElLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UZ0tJQ0FnSUM4dklHTjVZMnhsSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0oyTjVZMnhsSnlCOUtRb2dJQ0FnWW5sMFpXTmZNQ0F2THlBaVkzbGpiR1VpQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZNVGcxQ2lBZ0lDQXZMeUJ2Y0M1QmNIQk1iMk5oYkM1d2RYUW9WSGh1TG5ObGJtUmxjaXdnUW5sMFpYTW9KMk41WTJ4bEp5a3NJSFJvYVhNdVkzbGpiR1V1ZG1Gc2RXVXBDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnYzNkaGNBb2dJQ0FnWW5sMFpXTmZNQ0F2THlBaVkzbGpiR1VpQ2lBZ0lDQmthV2NnTWdvZ0lDQWdZWEJ3WDJ4dlkyRnNYM0IxZEFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPakU0TmdvZ0lDQWdMeThnWlcxcGRDZ25SMkYwWlU5d1pXNWxaQ2NzSUZSNGJpNXpaVzVrWlhJc0lIUmhjbWRsZEN3Z2RXNTBhV3dzSUhSb2FYTXVZM2xqYkdVdWRtRnNkV1VwQ2lBZ0lDQjBlRzRnVTJWdVpHVnlDaUFnSUNCemQyRndDaUFnSUNCcGRHOWlDaUFnSUNCemQyRndDaUFnSUNCMWJtTnZkbVZ5SURJS0lDQWdJR052Ym1OaGRBb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnY0hWemFHSjVkR1Z6SURCNE1UVTNabUk1T1dJZ0x5OGdiV1YwYUc5a0lDSkhZWFJsVDNCbGJtVmtLR0ZrWkhKbGMzTXNZbmwwWlZzek1sMHNkV2x1ZERZMExIVnBiblEyTkNraUNpQWdJQ0J6ZDJGd0NpQWdJQ0JqYjI1allYUUtJQ0FnSUd4dlp3b2dJQ0FnY21WMGMzVmlDZ3BuWVhSbFgySnZiMnhmWm1Gc2MyVkFPRG9LSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCaUlHZGhkR1ZmWW05dmJGOXRaWEpuWlVBNUNncG5ZWFJsWDJKdmIyeGZabUZzYzJWQU5Eb0tJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JpSUdkaGRHVmZZbTl2YkY5dFpYSm5aVUExQ2dvS0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qcFZjR1JoZEdWeUxtTmhibU5sYkZ0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNtTmhibU5sYkRvS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94T1RFS0lDQWdJQzh2SUc5d0xrRndjRXh2WTJGc0xtUmxiR1YwWlNoVWVHNHVjMlZ1WkdWeUxDQkNlWFJsY3lnbmRHRnlaMlYwSnlrcENpQWdJQ0IwZUc0Z1UyVnVaR1Z5Q2lBZ0lDQmllWFJsWXlBeE5DQXZMeUFpZEdGeVoyVjBJZ29nSUNBZ1lYQndYMnh2WTJGc1gyUmxiQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRTVNZ29nSUNBZ0x5OGdiM0F1UVhCd1RHOWpZV3d1WkdWc1pYUmxLRlI0Ymk1elpXNWtaWElzSUVKNWRHVnpLQ2RoY0hCeWIzWmhiQ2NwS1FvZ0lDQWdkSGh1SUZObGJtUmxjZ29nSUNBZ1lubDBaV01nTVRVZ0x5OGdJbUZ3Y0hKdmRtRnNJZ29nSUNBZ1lYQndYMnh2WTJGc1gyUmxiQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qRTVNd29nSUNBZ0x5OGdiM0F1UVhCd1RHOWpZV3d1WkdWc1pYUmxLRlI0Ymk1elpXNWtaWElzSUVKNWRHVnpLQ2QxYm5ScGJDY3BLUW9nSUNBZ2RIaHVJRk5sYm1SbGNnb2dJQ0FnWW5sMFpXTWdNVFlnTHk4Z0luVnVkR2xzSWdvZ0lDQWdZWEJ3WDJ4dlkyRnNYMlJsYkFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPakU1TkFvZ0lDQWdMeThnYjNBdVFYQndURzlqWVd3dVpHVnNaWFJsS0ZSNGJpNXpaVzVrWlhJc0lFSjVkR1Z6S0NkamVXTnNaU2NwS1FvZ0lDQWdkSGh1SUZObGJtUmxjZ29nSUNBZ1lubDBaV05mTUNBdkx5QWlZM2xqYkdVaUNpQWdJQ0JoY0hCZmJHOWpZV3hmWkdWc0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRrMUNpQWdJQ0F2THlCbGJXbDBLQ2RIWVhSbFEyRnVZMlZzYkdWa0p5d2dWSGh1TG5ObGJtUmxjaWtLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlRFZoTkRrd1pHRTJJQzh2SUcxbGRHaHZaQ0FpUjJGMFpVTmhibU5sYkd4bFpDaGhaR1J5WlhOektTSUtJQ0FnSUhSNGJpQlRaVzVrWlhJS0lDQWdJR052Ym1OaGRBb2dJQ0FnYkc5bkNpQWdJQ0J5WlhSemRXSUtDZ292THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02T2xWd1pHRjBaWEl1YzJWMFVtOXpkR1Z5S0dGa2JXbHVjem9nWW5sMFpYTXBJQzArSUdKNWRHVnpPZ3B6WlhSU2IzTjBaWEk2Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZOVFFLSUNBZ0lDOHZJSEJ5YVhaaGRHVWdjMlYwVW05emRHVnlLR0ZrYldsdWN6b2dVbTl6ZEdWeUtUb2dkbTlwWkNCN0NpQWdJQ0J3Y205MGJ5QXhJREVLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzFOUW9nSUNBZ0x5OGdZMjl1YzNRZ2JpQTlJR0ZrYldsdWN5NXNaVzVuZEdnS0lDQWdJR1p5WVcxbFgyUnBaeUF0TVFvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHVjRkSEpoWTNSZmRXbHVkREUySUM4dklHOXVJR1Z5Y205eU9pQnBiblpoYkdsa0lHRnljbUY1SUd4bGJtZDBhQ0JvWldGa1pYSUtJQ0FnSUdSMWNBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pVMkNpQWdJQ0F2THlCaGMzTmxjblFvYmlBK1BTQXpJQ1ltSUc0Z1BEMGdNVEVnSmlZZ2JpQWxJRElnUFQwOUlERXNJQ2RsZUhCbFkzUmxaQ0F6SUhSdklERXhJRzlrWkNCelpXRjBjeWNwQ2lBZ0lDQndkWE5vYVc1MElETUtJQ0FnSUQ0OUNpQWdJQ0JpZWlCelpYUlNiM04wWlhKZlltOXZiRjltWVd4elpVQTBDaUFnSUNCa2RYQUtJQ0FnSUhCMWMyaHBiblFnTVRFS0lDQWdJRHc5Q2lBZ0lDQmllaUJ6WlhSU2IzTjBaWEpmWW05dmJGOW1ZV3h6WlVBMENpQWdJQ0JrZFhBS0lDQWdJR2x1ZEdOZk15QXZMeUF5Q2lBZ0lDQWxDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb2dJQ0FnUFQwS0lDQWdJR0o2SUhObGRGSnZjM1JsY2w5aWIyOXNYMlpoYkhObFFEUUtJQ0FnSUdsdWRHTmZNU0F2THlBeENncHpaWFJTYjNOMFpYSmZZbTl2YkY5dFpYSm5aVUExT2dvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPalUyQ2lBZ0lDQXZMeUJoYzNObGNuUW9iaUErUFNBeklDWW1JRzRnUEQwZ01URWdKaVlnYmlBbElESWdQVDA5SURFc0lDZGxlSEJsWTNSbFpDQXpJSFJ2SURFeElHOWtaQ0J6WldGMGN5Y3BDaUFnSUNCaGMzTmxjblFnTHk4Z1pYaHdaV04wWldRZ015QjBieUF4TVNCdlpHUWdjMlZoZEhNS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem8xTndvZ0lDQWdMeThnWm05eUlDaGpiMjV6ZENCcElHOW1JSFZ5WVc1blpTaHVLU2tnZXdvZ0lDQWdhVzUwWTE4d0lDOHZJREFLQ25ObGRGSnZjM1JsY2w5bWIzSmZhR1ZoWkdWeVFEWTZDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk5UY0tJQ0FnSUM4dklHWnZjaUFvWTI5dWMzUWdhU0J2WmlCMWNtRnVaMlVvYmlrcElIc0tJQ0FnSUdSMWNBb2dJQ0FnWkdsbklESUtJQ0FnSUR3S0lDQWdJR0o2SUhObGRGSnZjM1JsY2w5aFpuUmxjbDltYjNKQU1UTUtDbk5sZEZKdmMzUmxjbDkzYUdsc1pWOTBiM0JBTVRnNkNpQWdJQ0J3ZFhOb2FXNTBJRFEyTUFvZ0lDQWdaMnh2WW1Gc0lFOXdZMjlrWlVKMVpHZGxkQW9nSUNBZ1Bnb2dJQ0FnWW5vZ2MyVjBVbTl6ZEdWeVgyRm1kR1Z5WDNkb2FXeGxRREl6Q2lBZ0lDQnBkSGh1WDJKbFoybHVDaUFnSUNCd2RYTm9hVzUwSURZZ0x5OGdZWEJ3YkFvZ0lDQWdhWFI0Ymw5bWFXVnNaQ0JVZVhCbFJXNTFiUW9nSUNBZ2NIVnphR2x1ZENBMUlDOHZJRVJsYkdWMFpVRndjR3hwWTJGMGFXOXVDaUFnSUNCcGRIaHVYMlpwWld4a0lFOXVRMjl0Y0d4bGRHbHZiZ29nSUNBZ1lubDBaV01nTVRjZ0x5OGdNSGd3TmpneE1ERUtJQ0FnSUdsMGVHNWZabWxsYkdRZ1FYQndjbTkyWVd4UWNtOW5jbUZ0Q2lBZ0lDQmllWFJsWXlBeE55QXZMeUF3ZURBMk9ERXdNUW9nSUNBZ2FYUjRibDltYVdWc1pDQkRiR1ZoY2xOMFlYUmxVSEp2WjNKaGJRb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJR2wwZUc1ZlptbGxiR1FnUm1WbENpQWdJQ0JwZEhodVgzTjFZbTFwZEFvZ0lDQWdZaUJ6WlhSU2IzTjBaWEpmZDJocGJHVmZkRzl3UURFNENncHpaWFJTYjNOMFpYSmZZV1owWlhKZmQyaHBiR1ZBTWpNNkNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TmpBS0lDQWdJQzh2SUdOdmJuTjBJR0ZrWkhKbGMzTWdQU0JoWkcxcGJuTXVZWFFvYVNrdVlubDBaWE1LSUNBZ0lHWnlZVzFsWDJScFp5QXRNUW9nSUNBZ1pYaDBjbUZqZENBeUlEQUtJQ0FnSUdSMWNBb2dJQ0FnWTI5MlpYSWdNd29nSUNBZ1pHbG5JREVLSUNBZ0lHbHVkR05mTWlBdkx5QXpNZ29nSUNBZ0tnb2dJQ0FnYVc1MFkxOHlJQzh2SURNeUNpQWdJQ0JsZUhSeVlXTjBNeUF2THlCdmJpQmxjbkp2Y2pvZ2FXNWtaWGdnWVdOalpYTnpJR2x6SUc5MWRDQnZaaUJpYjNWdVpITUtJQ0FnSUdSMWNBb2dJQ0FnWTI5MlpYSWdNd29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qWXhDaUFnSUNBdkx5QmhjM05sY25Rb0lXRmtaSEpsYzNNdVpYRjFZV3h6S0Vkc2IySmhiQzU2WlhKdlFXUmtjbVZ6Y3k1aWVYUmxjeWtzSUNkNlpYSnZJR0ZrYldsdUp5a0tJQ0FnSUdkc2IySmhiQ0JhWlhKdlFXUmtjbVZ6Y3dvZ0lDQWdQVDBLSUNBZ0lDRUtJQ0FnSUdGemMyVnlkQ0F2THlCNlpYSnZJR0ZrYldsdUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TmpJS0lDQWdJQzh2SUdadmNpQW9ZMjl1YzNRZ2FpQnZaaUIxY21GdVoyVW9hU2twSUhzS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2dwelpYUlNiM04wWlhKZlptOXlYMmhsWVdSbGNrQTRPZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qWXlDaUFnSUNBdkx5Qm1iM0lnS0dOdmJuTjBJR29nYjJZZ2RYSmhibWRsS0drcEtTQjdDaUFnSUNCa2RYQUtJQ0FnSUdScFp5QXlDaUFnSUNBOENpQWdJQ0JpZWlCelpYUlNiM04wWlhKZllXWjBaWEpmWm05eVFERXhDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk5qTUtJQ0FnSUM4dklHRnpjMlZ5ZENnaFlXUmtjbVZ6Y3k1bGNYVmhiSE1vWVdSdGFXNXpMbUYwS0dvcExtSjVkR1Z6S1N3Z0oyUjFjR3hwWTJGMFpTQmhaRzFwYmljcENpQWdJQ0JrZFhBS0lDQWdJR2x1ZEdOZk1pQXZMeUF6TWdvZ0lDQWdLZ29nSUNBZ1pHbG5JRFVLSUNBZ0lITjNZWEFLSUNBZ0lHbHVkR05mTWlBdkx5QXpNZ29nSUNBZ1pYaDBjbUZqZERNZ0x5OGdiMjRnWlhKeWIzSTZJR2x1WkdWNElHRmpZMlZ6Y3lCcGN5QnZkWFFnYjJZZ1ltOTFibVJ6Q2lBZ0lDQmthV2NnTkFvZ0lDQWdQVDBLSUNBZ0lDRUtJQ0FnSUdGemMyVnlkQ0F2THlCa2RYQnNhV05oZEdVZ1lXUnRhVzRLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzJNZ29nSUNBZ0x5OGdabTl5SUNoamIyNXpkQ0JxSUc5bUlIVnlZVzVuWlNocEtTa2dld29nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUNzS0lDQWdJR0lnYzJWMFVtOXpkR1Z5WDJadmNsOW9aV0ZrWlhKQU9Bb0tjMlYwVW05emRHVnlYMkZtZEdWeVgyWnZja0F4TVRvS0lDQWdJSEJ2Y0FvZ0lDQWdkVzVqYjNabGNpQXpDaUFnSUNCd2IzQUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvNUNpQWdJQ0F2THlCeVpYUjFjbTRnUW5sMFpYTW9jSEpsWm1sNEtTNWpiMjVqWVhRb2IzQXVhWFJ2WWloelpXRjBLU2tLSUNBZ0lHUjFjQW9nSUNBZ2FYUnZZZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qWTFDaUFnSUNBdkx5QnZjQzVCY0hCSGJHOWlZV3d1Y0hWMEtITmxZWFJMWlhrb0oyRW5MQ0JwS1N3Z1lXUmtjbVZ6Y3lrS0lDQWdJR0o1ZEdWaklEY2dMeThnSW1FaUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02T1FvZ0lDQWdMeThnY21WMGRYSnVJRUo1ZEdWektIQnlaV1pwZUNrdVkyOXVZMkYwS0c5d0xtbDBiMklvYzJWaGRDa3BDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzJOUW9nSUNBZ0x5OGdiM0F1UVhCd1IyeHZZbUZzTG5CMWRDaHpaV0YwUzJWNUtDZGhKeXdnYVNrc0lHRmtaSEpsYzNNcENpQWdJQ0IxYm1OdmRtVnlJRE1LSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZOVGNLSUNBZ0lDOHZJR1p2Y2lBb1kyOXVjM1FnYVNCdlppQjFjbUZ1WjJVb2Jpa3BJSHNLSUNBZ0lHbHVkR05mTVNBdkx5QXhDaUFnSUNBckNpQWdJQ0JpSUhObGRGSnZjM1JsY2w5bWIzSmZhR1ZoWkdWeVFEWUtDbk5sZEZKdmMzUmxjbDloWm5SbGNsOW1iM0pBTVRNNkNpQWdJQ0J3YjNBS0lDQWdJR1IxY0FvS2MyVjBVbTl6ZEdWeVgzZG9hV3hsWDNSdmNFQXhORG9LSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzJOd29nSUNBZ0x5OGdabTl5SUNoc1pYUWdhVG9nZFdsdWREWTBJRDBnYmpzZ2FTQThJSFJvYVhNdWMyVmhkSE11ZG1Gc2RXVTdJR2tyS3lrZ2V3b2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem94TkFvZ0lDQWdMeThnYzJWaGRITWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuYzJWaGRITW5JSDBwQ2lBZ0lDQmllWFJsWTE4eElDOHZJQ0p6WldGMGN5SUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvMk53b2dJQ0FnTHk4Z1ptOXlJQ2hzWlhRZ2FUb2dkV2x1ZERZMElEMGdianNnYVNBOElIUm9hWE11YzJWaGRITXVkbUZzZFdVN0lHa3JLeWtnZXdvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUdGemMyVnlkQ0F2THlCamFHVmpheUJIYkc5aVlXeFRkR0YwWlNCbGVHbHpkSE1LSUNBZ0lHUnBaeUF4Q2lBZ0lDQStDaUFnSUNCaWVpQnpaWFJTYjNOMFpYSmZZV1owWlhKZmQyaHBiR1ZBTVRZS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem81Q2lBZ0lDQXZMeUJ5WlhSMWNtNGdRbmwwWlhNb2NISmxabWw0S1M1amIyNWpZWFFvYjNBdWFYUnZZaWh6WldGMEtTa0tJQ0FnSUdSMWNBb2dJQ0FnYVhSdllnb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pZNENpQWdJQ0F2THlCdmNDNUJjSEJIYkc5aVlXd3VaR1ZzWlhSbEtITmxZWFJMWlhrb0oyRW5MQ0JwS1NrS0lDQWdJR0o1ZEdWaklEY2dMeThnSW1FaUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02T1FvZ0lDQWdMeThnY21WMGRYSnVJRUo1ZEdWektIQnlaV1pwZUNrdVkyOXVZMkYwS0c5d0xtbDBiMklvYzJWaGRDa3BDaUFnSUNCa2FXY2dNUW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZOamdLSUNBZ0lDOHZJRzl3TGtGd2NFZHNiMkpoYkM1a1pXeGxkR1VvYzJWaGRFdGxlU2duWVNjc0lHa3BLUW9nSUNBZ1lYQndYMmRzYjJKaGJGOWtaV3dLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzJPUW9nSUNBZ0x5OGdiM0F1UVhCd1IyeHZZbUZzTG1SbGJHVjBaU2h6WldGMFMyVjVLQ2QySnl3Z2FTa3BDaUFnSUNCaWVYUmxZeUEwSUM4dklDSjJJZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qa0tJQ0FnSUM4dklISmxkSFZ5YmlCQ2VYUmxjeWh3Y21WbWFYZ3BMbU52Ym1OaGRDaHZjQzVwZEc5aUtITmxZWFFwS1FvZ0lDQWdjM2RoY0FvZ0lDQWdZMjl1WTJGMENpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TmprS0lDQWdJQzh2SUc5d0xrRndjRWRzYjJKaGJDNWtaV3hsZEdVb2MyVmhkRXRsZVNnbmRpY3NJR2twS1FvZ0lDQWdZWEJ3WDJkc2IySmhiRjlrWld3S0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem8yTndvZ0lDQWdMeThnWm05eUlDaHNaWFFnYVRvZ2RXbHVkRFkwSUQwZ2Jqc2dhU0E4SUhSb2FYTXVjMlZoZEhNdWRtRnNkV1U3SUdrckt5a2dld29nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUNzS0lDQWdJR0lnYzJWMFVtOXpkR1Z5WDNkb2FXeGxYM1J2Y0VBeE5Bb0tjMlYwVW05emRHVnlYMkZtZEdWeVgzZG9hV3hsUURFMk9nb2dJQ0FnY0c5d0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRRS0lDQWdJQzh2SUhObFlYUnpJRDBnUjJ4dlltRnNVM1JoZEdVOGRXbHVkRFkwUGloN0lHdGxlVG9nSjNObFlYUnpKeUI5S1FvZ0lDQWdZbmwwWldOZk1TQXZMeUFpYzJWaGRITWlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk56RUtJQ0FnSUM4dklIUm9hWE11YzJWaGRITXVkbUZzZFdVZ1BTQnVDaUFnSUNCemQyRndDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ1puSmhiV1ZmWkdsbklDMHhDaUFnSUNCeVpYUnpkV0lLQ25ObGRGSnZjM1JsY2w5aWIyOXNYMlpoYkhObFFEUTZDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnWWlCelpYUlNiM04wWlhKZlltOXZiRjl0WlhKblpVQTFDZ29LTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pwVmNHUmhkR1Z5TG1Ga2JXbHVVMlZoZENncElDMCtJSFZwYm5RMk5Eb0tZV1J0YVc1VFpXRjBPZ29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qYzBDaUFnSUNBdkx5QndjbWwyWVhSbElHRmtiV2x1VTJWaGRDZ3BPaUIxYVc1ME5qUWdld29nSUNBZ2NISnZkRzhnTUNBeENpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TnpVS0lDQWdJQzh2SUdadmNpQW9ZMjl1YzNRZ2FTQnZaaUIxY21GdVoyVW9kR2hwY3k1elpXRjBjeTUyWVd4MVpTa3BJSHNLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk1UUUtJQ0FnSUM4dklITmxZWFJ6SUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0ozTmxZWFJ6SnlCOUtRb2dJQ0FnWW5sMFpXTmZNU0F2THlBaWMyVmhkSE1pQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZOelVLSUNBZ0lDOHZJR1p2Y2lBb1kyOXVjM1FnYVNCdlppQjFjbUZ1WjJVb2RHaHBjeTV6WldGMGN5NTJZV3gxWlNrcElIc0tJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ1IyeHZZbUZzVTNSaGRHVWdaWGhwYzNSekNpQWdJQ0JwYm5Salh6QWdMeThnTUFvS1lXUnRhVzVUWldGMFgyWnZjbDlvWldGa1pYSkFNVG9LSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzNOUW9nSUNBZ0x5OGdabTl5SUNoamIyNXpkQ0JwSUc5bUlIVnlZVzVuWlNoMGFHbHpMbk5sWVhSekxuWmhiSFZsS1NrZ2V3b2dJQ0FnWkhWd2JpQXlDaUFnSUNCa2FXY2dNd29nSUNBZ1BBb2dJQ0FnWVhOelpYSjBJQzh2SUc1dmRDQmhJR04xY25KbGJuUWdZV1J0YVc0S0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem81Q2lBZ0lDQXZMeUJ5WlhSMWNtNGdRbmwwWlhNb2NISmxabWw0S1M1amIyNWpZWFFvYjNBdWFYUnZZaWh6WldGMEtTa0tJQ0FnSUdsMGIySUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvM05nb2dJQ0FnTHk4Z1kyOXVjM1FnVzJGa1pISmxjM01zSUhCeVpYTmxiblJkSUQwZ2IzQXVRWEJ3UjJ4dlltRnNMbWRsZEVWNFFubDBaWE1vTUN3Z2MyVmhkRXRsZVNnbllTY3NJR2twS1FvZ0lDQWdZbmwwWldNZ055QXZMeUFpWVNJS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem81Q2lBZ0lDQXZMeUJ5WlhSMWNtNGdRbmwwWlhNb2NISmxabWw0S1M1amIyNWpZWFFvYjNBdWFYUnZZaWh6WldGMEtTa0tJQ0FnSUhOM1lYQUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qYzJDaUFnSUNBdkx5QmpiMjV6ZENCYllXUmtjbVZ6Y3l3Z2NISmxjMlZ1ZEYwZ1BTQnZjQzVCY0hCSGJHOWlZV3d1WjJWMFJYaENlWFJsY3lnd0xDQnpaV0YwUzJWNUtDZGhKeXdnYVNrcENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdjM2RoY0FvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvM053b2dJQ0FnTHk4Z1lYTnpaWEowS0hCeVpYTmxiblFzSUNkdGFYTnphVzVuSUdGa2JXbHVJSE5sWVhRbktRb2dJQ0FnWVhOelpYSjBJQzh2SUcxcGMzTnBibWNnWVdSdGFXNGdjMlZoZEFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPamM0Q2lBZ0lDQXZMeUJwWmlBb1lXUmtjbVZ6Y3k1bGNYVmhiSE1vVkhodUxuTmxibVJsY2k1aWVYUmxjeWtwSUhKbGRIVnliaUJwQ2lBZ0lDQjBlRzRnVTJWdVpHVnlDaUFnSUNBOVBRb2dJQ0FnWW5vZ1lXUnRhVzVUWldGMFgyRm1kR1Z5WDJsbVgyVnNjMlZBTkFvZ0lDQWdjM2RoY0FvZ0lDQWdjbVYwYzNWaUNncGhaRzFwYmxObFlYUmZZV1owWlhKZmFXWmZaV3h6WlVBME9nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pjMUNpQWdJQ0F2THlCbWIzSWdLR052Ym5OMElHa2diMllnZFhKaGJtZGxLSFJvYVhNdWMyVmhkSE11ZG1Gc2RXVXBLU0I3Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ0t3b2dJQ0FnWWlCaFpHMXBibE5sWVhSZlptOXlYMmhsWVdSbGNrQXhDZ29LTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pwVmNHUmhkR1Z5TG0xaGFtOXlhWFI1S0hObGNYVmxibU5sT2lCMWFXNTBOalFzSUhCaGVXeHZZV1E2SUdKNWRHVnpLU0F0UGlCMWFXNTBOalE2Q20xaGFtOXlhWFI1T2dvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPamcxQ2lBZ0lDQXZMeUJ3Y21sMllYUmxJRzFoYW05eWFYUjVLSE5sY1hWbGJtTmxPaUIxYVc1ME5qUXNJSEJoZVd4dllXUTZJR0o1ZEdWektUb2dZbTl2YkdWaGJpQjdDaUFnSUNCd2NtOTBieUF5SURFS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZPRFlLSUNBZ0lDOHZJR0Z6YzJWeWRDaHpaWEYxWlc1alpTQTlQVDBnZEdocGN5NXpaWEYxWlc1alpTNTJZV3gxWlN3Z0ozTjBZV3hsSUdkdmRtVnlibUZ1WTJVZ2MyVnhkV1Z1WTJVbktRb2dJQ0FnWkhWd0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRZS0lDQWdJQzh2SUhObGNYVmxibU5sSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0ozTmxjWFZsYm1ObEp5QjlLUW9nSUNBZ1lubDBaV05mTWlBdkx5QWljMlZ4ZFdWdVkyVWlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk9EWUtJQ0FnSUM4dklHRnpjMlZ5ZENoelpYRjFaVzVqWlNBOVBUMGdkR2hwY3k1elpYRjFaVzVqWlM1MllXeDFaU3dnSjNOMFlXeGxJR2R2ZG1WeWJtRnVZMlVnYzJWeGRXVnVZMlVuS1FvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUdGemMyVnlkQ0F2THlCamFHVmpheUJIYkc5aVlXeFRkR0YwWlNCbGVHbHpkSE1LSUNBZ0lHWnlZVzFsWDJScFp5QXRNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCemRHRnNaU0JuYjNabGNtNWhibU5sSUhObGNYVmxibU5sQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZPRGNLSUNBZ0lDOHZJR052Ym5OMElITmxZWFFnUFNCMGFHbHpMbUZrYldsdVUyVmhkQ2dwQ2lBZ0lDQmpZV3hzYzNWaUlHRmtiV2x1VTJWaGRBb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2pnNENpQWdJQ0F2THlCamIyNXpkQ0JpWVd4c2IzUWdQU0J2Y0M1emFHRXlOVFlvVkhodUxtRndjR3hwWTJGMGFXOXVRWEpuY3lnd0tTNWpiMjVqWVhRb2IzQXVhWFJ2WWloelpYRjFaVzVqWlNrcExtTnZibU5oZENod1lYbHNiMkZrS1NrS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURBS0lDQWdJR1p5WVcxbFgyUnBaeUF0TWdvZ0lDQWdhWFJ2WWdvZ0lDQWdaSFZ3Q2lBZ0lDQmpiM1psY2lBekNpQWdJQ0JqYjI1allYUUtJQ0FnSUdaeVlXMWxYMlJwWnlBdE1Rb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemFHRXlOVFlLSUNBZ0lHUjFjQW9nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02T1FvZ0lDQWdMeThnY21WMGRYSnVJRUo1ZEdWektIQnlaV1pwZUNrdVkyOXVZMkYwS0c5d0xtbDBiMklvYzJWaGRDa3BDaUFnSUNCcGRHOWlDaUFnSUNCa2RYQUtJQ0FnSUdOdmRtVnlJRElLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzRPUW9nSUNBZ0x5OGdiM0F1UVhCd1IyeHZZbUZzTG5CMWRDaHpaV0YwUzJWNUtDZDJKeXdnYzJWaGRDa3NJR0poYkd4dmRDa0tJQ0FnSUdKNWRHVmpJRFFnTHk4Z0luWWlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk9Rb2dJQ0FnTHk4Z2NtVjBkWEp1SUVKNWRHVnpLSEJ5WldacGVDa3VZMjl1WTJGMEtHOXdMbWwwYjJJb2MyVmhkQ2twQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJQzh2SUhWd1pHRjBaWEl1WVd4bmJ5NTBjem80T1FvZ0lDQWdMeThnYjNBdVFYQndSMnh2WW1Gc0xuQjFkQ2h6WldGMFMyVjVLQ2QySnl3Z2MyVmhkQ2tzSUdKaGJHeHZkQ2tLSUNBZ0lITjNZWEFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZPVEFLSUNBZ0lDOHZJR3hsZENCMmIzUmxjem9nZFdsdWREWTBJRDBnTUFvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzVNUW9nSUNBZ0x5OGdabTl5SUNoamIyNXpkQ0JwSUc5bUlIVnlZVzVuWlNoMGFHbHpMbk5sWVhSekxuWmhiSFZsS1NrZ2V3b2dJQ0FnWkhWd0NpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRRS0lDQWdJQzh2SUhObFlYUnpJRDBnUjJ4dlltRnNVM1JoZEdVOGRXbHVkRFkwUGloN0lHdGxlVG9nSjNObFlYUnpKeUI5S1FvZ0lDQWdZbmwwWldOZk1TQXZMeUFpYzJWaGRITWlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk9URUtJQ0FnSUM4dklHWnZjaUFvWTI5dWMzUWdhU0J2WmlCMWNtRnVaMlVvZEdocGN5NXpaV0YwY3k1MllXeDFaU2twSUhzS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMFgyVjRDaUFnSUNCaGMzTmxjblFnTHk4Z1kyaGxZMnNnUjJ4dlltRnNVM1JoZEdVZ1pYaHBjM1J6Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9LYldGcWIzSnBkSGxmWm05eVgyaGxZV1JsY2tBeE9nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2preENpQWdJQ0F2THlCbWIzSWdLR052Ym5OMElHa2diMllnZFhKaGJtZGxLSFJvYVhNdWMyVmhkSE11ZG1Gc2RXVXBLU0I3Q2lBZ0lDQmtkWEFLSUNBZ0lHUnBaeUF5Q2lBZ0lDQThDaUFnSUNCaWVpQnRZV3B2Y21sMGVWOWhablJsY2w5bWIzSkFOd29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qa0tJQ0FnSUM4dklISmxkSFZ5YmlCQ2VYUmxjeWh3Y21WbWFYZ3BMbU52Ym1OaGRDaHZjQzVwZEc5aUtITmxZWFFwS1FvZ0lDQWdaSFZ3Q2lBZ0lDQnBkRzlpQ2lBZ0lDQXZMeUIxY0dSaGRHVnlMbUZzWjI4dWRITTZPVElLSUNBZ0lDOHZJR052Ym5OMElGdGphRzlwWTJVc0lIQnlaWE5sYm5SZElEMGdiM0F1UVhCd1IyeHZZbUZzTG1kbGRFVjRRbmwwWlhNb01Dd2djMlZoZEV0bGVTZ25kaWNzSUdrcEtRb2dJQ0FnWW5sMFpXTWdOQ0F2THlBaWRpSUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvNUNpQWdJQ0F2THlCeVpYUjFjbTRnUW5sMFpYTW9jSEpsWm1sNEtTNWpiMjVqWVhRb2IzQXVhWFJ2WWloelpXRjBLU2tLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdMeThnZFhCa1lYUmxjaTVoYkdkdkxuUnpPamt5Q2lBZ0lDQXZMeUJqYjI1emRDQmJZMmh2YVdObExDQndjbVZ6Wlc1MFhTQTlJRzl3TGtGd2NFZHNiMkpoYkM1blpYUkZlRUo1ZEdWektEQXNJSE5sWVhSTFpYa29KM1luTENCcEtTa0tJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0J6ZDJGd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDJkbGRGOWxlQW9nSUNBZ2MzZGhjQW9nSUNBZ1puSmhiV1ZmWW5WeWVTQXdDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk9UTUtJQ0FnSUM4dklHbG1JQ2h3Y21WelpXNTBJQ1ltSUdOb2IybGpaUzVsY1hWaGJITW9ZbUZzYkc5MEtTa2dkbTkwWlhNckt3b2dJQ0FnWW5vZ2JXRnFiM0pwZEhsZllXWjBaWEpmYVdaZlpXeHpaVUExQ2lBZ0lDQm1jbUZ0WlY5a2FXY2dNQW9nSUNBZ1pHbG5JRFVLSUNBZ0lEMDlDaUFnSUNCaWVpQnRZV3B2Y21sMGVWOWhablJsY2w5cFpsOWxiSE5sUURVS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUNzS0lDQWdJR052ZG1WeUlESUtDbTFoYW05eWFYUjVYMkZtZEdWeVgybG1YMlZzYzJWQU5Ub0tJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pvNU1Rb2dJQ0FnTHk4Z1ptOXlJQ2hqYjI1emRDQnBJRzltSUhWeVlXNW5aU2gwYUdsekxuTmxZWFJ6TG5aaGJIVmxLU2tnZXdvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lDc0tJQ0FnSUdJZ2JXRnFiM0pwZEhsZlptOXlYMmhsWVdSbGNrQXhDZ3B0WVdwdmNtbDBlVjloWm5SbGNsOW1iM0pBTnpvS0lDQWdJSEJ2Y0c0Z01nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2prMUNpQWdJQ0F2THlCbGJXbDBLQ2RXYjNSbEp5d2djMlZ4ZFdWdVkyVXNJSE5sWVhRc0lHSmhiR3h2ZENrS0lDQWdJSFZ1WTI5MlpYSWdNd29nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JqYjI1allYUUtJQ0FnSUhWdVkyOTJaWElnTWdvZ0lDQWdZMjl1WTJGMENpQWdJQ0J3ZFhOb1lubDBaWE1nTUhneE56RmtaV1l3WWlBdkx5QnRaWFJvYjJRZ0lsWnZkR1VvZFdsdWREWTBMSFZwYm5RMk5DeGllWFJsV3pNeVhTa2lDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lHeHZad29nSUNBZ0x5OGdkWEJrWVhSbGNpNWhiR2R2TG5Sek9qazJDaUFnSUNBdkx5QnBaaUFvZG05MFpYTWdQRDBnZEdocGN5NXpaV0YwY3k1MllXeDFaU0F2SURJcElISmxkSFZ5YmlCbVlXeHpaUW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUM4dklIVndaR0YwWlhJdVlXeG5ieTUwY3pveE5Bb2dJQ0FnTHk4Z2MyVmhkSE1nUFNCSGJHOWlZV3hUZEdGMFpUeDFhVzUwTmpRK0tIc2dhMlY1T2lBbmMyVmhkSE1uSUgwcENpQWdJQ0JpZVhSbFkxOHhJQzh2SUNKelpXRjBjeUlLSUNBZ0lDOHZJSFZ3WkdGMFpYSXVZV3huYnk1MGN6bzVOZ29nSUNBZ0x5OGdhV1lnS0hadmRHVnpJRHc5SUhSb2FYTXVjMlZoZEhNdWRtRnNkV1VnTHlBeUtTQnlaWFIxY200Z1ptRnNjMlVLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2dSMnh2WW1Gc1UzUmhkR1VnWlhocGMzUnpDaUFnSUNCcGJuUmpYek1nTHk4Z01nb2dJQ0FnTHdvZ0lDQWdQRDBLSUNBZ0lHSjZJRzFoYW05eWFYUjVYMkZtZEdWeVgybG1YMlZzYzJWQU9Rb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJSE4zWVhBS0lDQWdJSEpsZEhOMVlnb0tiV0ZxYjNKcGRIbGZZV1owWlhKZmFXWmZaV3h6WlVBNU9nb2dJQ0FnTHk4Z2RYQmtZWFJsY2k1aGJHZHZMblJ6T2prM0NpQWdJQ0F2THlCMGFHbHpMbk5sY1hWbGJtTmxMblpoYkhWbElEMGdjMlZ4ZFdWdVkyVWdLeUF4Q2lBZ0lDQm1jbUZ0WlY5a2FXY2dMVElLSUNBZ0lHbHVkR05mTVNBdkx5QXhDaUFnSUNBckNpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02TVRZS0lDQWdJQzh2SUhObGNYVmxibU5sSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0ozTmxjWFZsYm1ObEp5QjlLUW9nSUNBZ1lubDBaV05mTWlBdkx5QWljMlZ4ZFdWdVkyVWlDaUFnSUNBdkx5QjFjR1JoZEdWeUxtRnNaMjh1ZEhNNk9UY0tJQ0FnSUM4dklIUm9hWE11YzJWeGRXVnVZMlV1ZG1Gc2RXVWdQU0J6WlhGMVpXNWpaU0FySURFS0lDQWdJSE4zWVhBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCMWNHUmhkR1Z5TG1Gc1oyOHVkSE02T1RnS0lDQWdJQzh2SUhKbGRIVnliaUIwY25WbENpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdjM2RoY0FvZ0lDQWdjbVYwYzNWaUNnPT0iLCJjbGVhciI6IkkzQnlZV2R0WVNCMlpYSnphVzl1SURFd0NpTndjbUZuYldFZ2RIbHdaWFJ5WVdOcklHWmhiSE5sQ2dvdkx5QkFZV3huYjNKaGJtUm1iM1Z1WkdGMGFXOXVMMkZzWjI5eVlXNWtMWFI1Y0dWelkzSnBjSFF2WW1GelpTMWpiMjUwY21GamRDNWtMblJ6T2pwQ1lYTmxRMjl1ZEhKaFkzUXVZMnhsWVhKVGRHRjBaVkJ5YjJkeVlXMG9LU0F0UGlCMWFXNTBOalE2Q20xaGFXNDZDaUFnSUNCd2RYTm9hVzUwSURFS0lDQWdJSEpsZEhWeWJnbz0ifSwiYnl0ZUNvZGUiOnsiYXBwcm92YWwiOiJDaUFFQUFFZ0FpWVNCV041WTJ4bEJYTmxZWFJ6Q0hObGNYVmxibU5sQ0hKbGJHVmhjMlZ6QVhZSVozVmhjbVJwWVc0SFkyOXVjMlZ1ZEFGaEJDcmZ5a1FFNVhTemd3UTJ2NU5mQkFGNCtVc0VjQ3pNQkFReDhtcWJCblJoY21kbGRBaGhjSEJ5YjNaaGJBVjFiblJwYkFNR2dRRWlnQUF4SURJREVrUXhHMGxCQUJrMkdnQkpSUVNCQTBVREp3Z1NRUUNmZ1FWRkFrbExBaEpFTVJ0QkFJQXhHUlJFTVJoQkFHSW5DU2NLZ2dNRUgxUkd1UVFhdHA3QkJDRmdGbm9uQ3ljTUp3Z25EVFlhQUk0SkFDa0FKQUFmQUJvQUZRQVFBQXNBQmdBQkFJZ0ROaU5EaUFLS0kwT0lBazBqUTRnQ0VDTkRpQUhSSTBPSUFaSWpRNGdCVENORGlBRG9JME9JQUwwalE0QUVsL1BVVHpZYUFJNEJBQU5DLzhLSUFFNGpReU14R1pDQkJob3hHQkJFTVJzVVJDTkRTd0luQ2hKQkFBZUJCRVVDUXY5V1N3SW5EQkpBQUFoTEFpY0pFa0VBQmlWRkFrTC9RRXNDSndzU1FBQUlTd0luRFJKQi96QWpSUUpDL3lvMkdnRkhBaUpaSkFzbENFd1ZFa1EyR2dKSEFoVWtFa1F5QXhORU1UV0JPQkpCQURJeE5JRUVFa0VBS2pFM0pSSkJBQ014TmlVU1FRQWNJMFFuQlV4bkp3WXhGMmNwSW1jcUkyY29JbWNySW1lSUFuVklpU0pDLytFMkdnRkpGWUVJRWtSSkZ5SXFaVVFTUklnRERoWW5CRXNCVUdsUWdBUzBjN0VCVEZDd2lZb0FBRFlhQVVjQ0ZZRUlFa1FYTmhvQ1NVNENTUlVrRWtRMkdnTkpUZ05KRlNRU1JGQ0lBdmhCQURNaWl3RmxSUUZBQUEwaUsyVkVTU1FNUkNNSUsweG5NUmVMQWtsT0FsQ0xBVWxQQW1lTEFFeFFURkNBQkpuMlpDdE1VTENKaWdBQU5ob0JSd0lWZ1FnU1JCYzJHZ0pKVGdKSkZTUVNSQ0pMQVdWRkFVU0lBcDVCQUJxTEFVbHBJaXRsUkNNSksweG5pd0JNVUlBRXJ1OU9xVXhRc0ltS0FBQTJHZ0ZIQWhXQkNCSkVGellhQWtsT0Fra2lXU1FMSlFoTEFSVVNSSWdDWFVFQUU0c0JpQUYrQVlzQVRGQ0FCTC9wQktCTVVMQ0ppZ0FBTmhvQlJ3SVZnUWdTUkJjMkdnSkpUZ0pKRlNRU1JFa3lBeE5FaUFJbFFRQVZKd1dMQVVsT0FtZUxBRXhRZ0FTL0RJZnZURkN3aVNJbkJXVkVNUUFTUUFBRWlBSGFTQ0lvWlVSSkpSZ1VSQ01JS0V4bklpcGxSQ01JS2t4bklpaGxSQll4QUZDQUJLWkIza0ZNVUxDSk5ob0JTUldCQ0JKRUZ5SW9aVVJKSlJnakVrUVdpQUc4UVFBY0lpaGxSQ01JS0V4bkp3WXhGMmNpS0dWRUZvQUVqVzJCZTB4UXNJazJHZ0ZKRlNRU1JEWWFBa2tWSkJKRU5ob0RTUlVrRWtRMkdnUkpUZ1JKRllFSUVrUVhTU0lvWlVRbEdCUkVNZ1lOUVFCdk1nYUJzT29CQ0VzQkQwRUFZaU5FSWtzRVpVRUFWVWtWZ1VBU1FRQk5JMFJKVndBZ1R3UVNSQ0luQm1WRVR3TVNSREVBSnc1UEJFbE9CR1l4QUNjUFR3Sm1NUUFuRUU4RFpqRUFJaWhsUkV3b1N3Sm1NUUJNRmt4UEFsQlBBbEJNVUlBRUZYKzVtMHhRc0lraVF2K3dJa0wvbXpFQUp3NW9NUUFuRDJneEFDY1FhREVBS0dpQUJGcEpEYVl4QUZDd2lZb0JBWXYvSWxsSmdRTVBRUUNoU1lFTERrRUFta2tsR0NNU1FRQ1NJMFFpU1VzQ0RFRUFZNEhNQXpJTURVRUFHTEdCQnJJUWdRV3lHU2NSc2g0bkViSWZJcklCczBMLzM0di9Wd0lBU1U0RFN3RWtDeVJZU1U0RE1nTVNGRVFpU1VzQ0RFRUFFa2trQzBzRlRDUllTd1FTRkVRakNFTC81MGhQQTBoSkZpY0hURkJQQTJjakNFTC9sa2hKSWlsbFJFc0JEVUVBRWtrV0p3ZExBVkJwSndSTVVHa2pDRUwvNUVncFRHZUwvNGtpUXY5cmlnQUJJaWxsUkNKSEFrc0RERVFXSndkTVVDSk1aVVF4QUJKQkFBSk1pU01JUXYva2lnSUJJa2txWlVTTC9oSkVpUC9OTmhvQWkvNFdTVTREVUl2L1VBRkpUd0lXU1U0Q0p3Uk1VRXhuSWtrcFpVUWlTVXNDREVFQUlra1dKd1JNVUNKTVpVeU1BRUVBRG9zQVN3VVNRUUFHVHdJakNFNENJd2hDLzlkR0FrOERUd0pRVHdKUWdBUVhIZThMVEZDd0lpbGxSQ1VLRGtFQUF5Sk1pWXYrSXdncVRHY2pUSWs9IiwiY2xlYXIiOiJDb0VCUXc9PSJ9LCJjb21waWxlckluZm8iOnsiY29tcGlsZXIiOiJwdXlhIiwiY29tcGlsZXJWZXJzaW9uIjp7Im1ham9yIjo1LCJtaW5vciI6MTAsInBhdGNoIjoxLCJjb21taXRIYXNoIjpudWxsfX0sImV2ZW50cyI6W3sibmFtZSI6IlZvdGVXaXRoZHJhd24iLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH1dfSx7Im5hbWUiOiJWb3RlIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9LHsidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH1dfSx7Im5hbWUiOiJSZWxlYXNlQXBwcm92ZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJieXRlWzMyXSIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMyIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiUmVsZWFzZVJlbW92ZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6IlJvc3RlckNoYW5nZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDIiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6Ikd1YXJkaWFuQ2hhbmdlZCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH1dfSx7Im5hbWUiOiJQYXVzZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQxIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMiIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiUmVzdW1lZCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfV19LHsibmFtZSI6IkdhdGVPcGVuZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImZpZWxkMSIsImRlc2MiOm51bGx9LHsidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQzIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmllbGQ0IiwiZGVzYyI6bnVsbH1dfSx7Im5hbWUiOiJHYXRlQ2FuY2VsbGVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmaWVsZDEiLCJkZXNjIjpudWxsfV19XSwidGVtcGxhdGVWYXJpYWJsZXMiOnt9LCJzY3JhdGNoVmFyaWFibGVzIjp7fX0=";
    }

}

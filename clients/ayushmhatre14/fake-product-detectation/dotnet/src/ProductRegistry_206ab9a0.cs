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

namespace Arc56.Generated.ayushmhatre14.fake_product_detectation.ProductRegistry_206ab9a0
{


    //
    // ARC-4 supply-chain registry storing each 32-byte product ID in box storage.
    //
    public class ProductRegistryProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public ProductRegistryProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
            public class ProductRecord : AVMObjectType
            {
                public string Name { get; set; }

                public string BatchId { get; set; }

                public Algorand.Address Manufacturer { get; set; }

                public Algorand.Address Owner { get; set; }

                public byte Status { get; set; }

                public ulong CreatedAt { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vName = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vName.From(Name);
                    stringRef[ret.Count] = vName.Encode();
                    ret.AddRange(new byte[2]);
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vBatchId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vBatchId.From(BatchId);
                    stringRef[ret.Count] = vBatchId.Encode();
                    ret.AddRange(new byte[2]);
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vManufacturer = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vManufacturer.From(Manufacturer);
                    ret.AddRange(vManufacturer.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vOwner = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    vOwner.From(Owner);
                    ret.AddRange(vOwner.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStatus = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint8");
                    vStatus.From(Status);
                    ret.AddRange(vStatus.Encode());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vCreatedAt = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    vCreatedAt.From(CreatedAt);
                    ret.AddRange(vCreatedAt.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static ProductRecord Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var prefixOffset = 0;
                    var retPrefix = new byte[4] { bytes[0], bytes[1], bytes[2], bytes[3] };
                    if (retPrefix.SequenceEqual(Constants.RetPrefix))
                    {
                        prefixOffset = 4;
                        for (int i = 0; i < 4 && queue.Count > 0; i++) { queue.Dequeue(); }
                    }
                    var ret = new ProductRecord();
                    uint count = 0;
                    var indexName = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vName = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vName.Decode(bytes.Skip(indexName + prefixOffset).ToArray());
                    var valueName = vName.ToValue();
                    if (valueName is string vNameValue) { ret.Name = vNameValue; }
                    var indexBatchId = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vBatchId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vBatchId.Decode(bytes.Skip(indexBatchId + prefixOffset).ToArray());
                    var valueBatchId = vBatchId.ToValue();
                    if (valueBatchId is string vBatchIdValue) { ret.BatchId = vBatchIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vManufacturer = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vManufacturer.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueManufacturer = vManufacturer.ToValue();
                    if (valueManufacturer is Algorand.Address vManufacturerValue) { ret.Manufacturer = vManufacturerValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vOwner = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vOwner.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueOwner = vOwner.ToValue();
                    if (valueOwner is Algorand.Address vOwnerValue) { ret.Owner = vOwnerValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStatus = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint8");
                    count = vStatus.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStatus = vStatus.ToValue();
                    if (valueStatus is byte vStatusValue) { ret.Status = vStatusValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vCreatedAt = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vCreatedAt.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueCreatedAt = vCreatedAt.ToValue();
                    if (valueCreatedAt is ulong vCreatedAtValue) { ret.CreatedAt = vCreatedAtValue; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as ProductRecord);
                }
                public bool Equals(ProductRecord? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(ProductRecord left, ProductRecord right)
                {
                    return EqualityComparer<ProductRecord>.Default.Equals(left, right);
                }
                public static bool operator !=(ProductRecord left, ProductRecord right)
                {
                    return !(left == right);
                }

            }

            public class GetProductReturn : AVMObjectType
            {
                public Structs.ProductRecord Field0 { get; set; } = new Structs.ProductRecord();

                public bool Field1 { get; set; }

                public byte[] ToByteArray()
                {
                    var ret = new List<byte>();
                    var stringRef = new Dictionary<int, byte[]>();
                    stringRef[ret.Count] = Field0.ToByteArray();
                    ret.AddRange(new byte[2]);
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("bool");
                    vField1.From(Field1);
                    ret.AddRange(vField1.Encode());
                    foreach (var item in stringRef)
                    {
                        var b1 = ret.Count;
                        ret[item.Key] = Convert.ToByte(b1 / 256);
                        ret[item.Key + 1] = Convert.ToByte(b1 % 256);
                        ret.AddRange(item.Value);
                    }
                    return ret.ToArray();

                }

                public static GetProductReturn Parse(byte[] bytes)
                {
                    var queue = new Queue<byte>(bytes);
                    var prefixOffset = 0;
                    var retPrefix = new byte[4] { bytes[0], bytes[1], bytes[2], bytes[3] };
                    if (retPrefix.SequenceEqual(Constants.RetPrefix))
                    {
                        prefixOffset = 4;
                        for (int i = 0; i < 4 && queue.Count > 0; i++) { queue.Dequeue(); }
                    }
                    var ret = new GetProductReturn();
                    uint count = 0;
                    var indexField0 = queue.Dequeue() * 256 + queue.Dequeue();
                    ret.Field0 = Structs.ProductRecord.Parse(bytes.Skip(indexField0 + prefixOffset).ToArray());
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vField1 = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("bool");
                    count = vField1.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueField1 = vField1.ToValue();
                    if (valueField1 is bool vField1Value) { ret.Field1 = vField1Value; }
                    return ret;

                }

                public override string ToString()
                {
                    return $"{this.GetType().ToString()} {BitConverter.ToString(ToByteArray()).Replace("-", "")}";
                }
                public override bool Equals(object? obj)
                {
                    return Equals(obj as GetProductReturn);
                }
                public bool Equals(GetProductReturn? other)
                {
                    return other is not null && ToByteArray().SequenceEqual(other.ToByteArray());
                }
                public override int GetHashCode()
                {
                    return ToByteArray().GetHashCode();
                }
                public static bool operator ==(GetProductReturn left, GetProductReturn right)
                {
                    return EqualityComparer<GetProductReturn>.Default.Equals(left, right);
                }
                public static bool operator !=(GetProductReturn left, GetProductReturn right)
                {
                    return !(left == right);
                }

            }

        }

        public class Events
        {
            public class ProductRegisteredEvent
            {
                public static readonly byte[] Selector = new byte[4] { 236, 181, 129, 35 };
                public const string Signature = "ProductRegistered(byte[32],string,string,address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public byte[] Id { get; set; }
                public string Name { get; set; }
                public string BatchId { get; set; }
                public Algorand.Address Manufacturer { get; set; }
                public ulong CreatedAt { get; set; }

                public static ProductRegisteredEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ProductRegisteredEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueId = vId.ToValue();
                    if (valueId is byte[] vIdValue) { ret.Id = vIdValue; }
                    var indexName = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vName = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vName.Decode(eventData.Skip(indexName).ToArray());
                    var valueName = vName.ToValue();
                    if (valueName is string vNameValue) { ret.Name = vNameValue; }
                    var indexBatchId = queue.Dequeue() * 256 + queue.Dequeue();
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vBatchId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("string");
                    vBatchId.Decode(eventData.Skip(indexBatchId).ToArray());
                    var valueBatchId = vBatchId.ToValue();
                    if (valueBatchId is string vBatchIdValue) { ret.BatchId = vBatchIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vManufacturer = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vManufacturer.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueManufacturer = vManufacturer.ToValue();
                    if (valueManufacturer is Algorand.Address vManufacturerValue) { ret.Manufacturer = vManufacturerValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vCreatedAt = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vCreatedAt.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueCreatedAt = vCreatedAt.ToValue();
                    if (valueCreatedAt is ulong vCreatedAtValue) { ret.CreatedAt = vCreatedAtValue; }
                    return ret;

                }

            }

            public class ProductTransferredEvent
            {
                public static readonly byte[] Selector = new byte[4] { 58, 196, 119, 50 };
                public const string Signature = "ProductTransferred(byte[32],address,address,uint8,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public byte[] Id { get; set; }
                public Algorand.Address FromAddr { get; set; }
                public Algorand.Address ToAddr { get; set; }
                public byte Status { get; set; }
                public ulong Timestamp { get; set; }

                public static ProductTransferredEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ProductTransferredEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueId = vId.ToValue();
                    if (valueId is byte[] vIdValue) { ret.Id = vIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vFromAddr = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vFromAddr.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueFromAddr = vFromAddr.ToValue();
                    if (valueFromAddr is Algorand.Address vFromAddrValue) { ret.FromAddr = vFromAddrValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vToAddr = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vToAddr.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueToAddr = vToAddr.ToValue();
                    if (valueToAddr is Algorand.Address vToAddrValue) { ret.ToAddr = vToAddrValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vStatus = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint8");
                    count = vStatus.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueStatus = vStatus.ToValue();
                    if (valueStatus is byte vStatusValue) { ret.Status = vStatusValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vTimestamp = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("uint64");
                    count = vTimestamp.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueTimestamp = vTimestamp.ToValue();
                    if (valueTimestamp is ulong vTimestampValue) { ret.Timestamp = vTimestampValue; }
                    return ret;

                }

            }

            public class ProductSoldEvent
            {
                public static readonly byte[] Selector = new byte[4] { 174, 60, 35, 249 };
                public const string Signature = "ProductSold(byte[32],address,uint64)";
                public static bool Matches(byte[] log) { return log != null && log.Length >= 4 && log[0] == Selector[0] && log[1] == Selector[1] && log[2] == Selector[2] && log[3] == Selector[3]; }
                public byte[] Id { get; set; }
                public Algorand.Address Seller { get; set; }
                public ulong Timestamp { get; set; }

                public static ProductSoldEvent Decode(byte[] log)
                {
                    if (!Matches(log)) throw new Exception("Log does not match event selector");
                    var ret = new ProductSoldEvent();
                    var eventData = log.Skip(4).ToArray();
                    var queue = new Queue<byte>(eventData);
                    uint count = 0;
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vId = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("byte[32]");
                    count = vId.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueId = vId.ToValue();
                    if (valueId is byte[] vIdValue) { ret.Id = vIdValue; }
                    AVM.ClientGenerator.ABI.ARC4.Types.WireType vSeller = AVM.ClientGenerator.ABI.ARC4.Types.WireType.FromABIDescription("address");
                    count = vSeller.Decode(queue.ToArray());
                    for (int i = 0; i < Convert.ToInt32(count); i++) { queue.Dequeue(); }
                    var valueSeller = vSeller.ToValue();
                    if (valueSeller is Algorand.Address vSellerValue) { ret.Seller = vSellerValue; }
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
        ///
        ///</summary>
        /// <param name="id"> </param>
        /// <param name="name"> </param>
        /// <param name="batch_id"> </param>
        public async Task CreateProduct(byte[] id, string name, string batch_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 15, 133, 28, 5 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var batch_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); batch_idAbi.From(batch_id);

            var result = await base.CallApp(new List<object> { abiHandle, idAbi, nameAbi, batch_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> CreateProduct_Transactions(byte[] id, string name, string batch_id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 15, 133, 28, 5 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var batch_idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); batch_idAbi.From(batch_id);

            return await base.MakeTransactionList(new List<object> { abiHandle, idAbi, nameAbi, batch_idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="id"> </param>
        /// <param name="new_owner"> </param>
        /// <param name="to_retailer"> </param>
        public async Task TransferProduct(byte[] id, Algorand.Address new_owner, bool to_retailer, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 45, 82, 138, 66 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);
            var new_ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); new_ownerAbi.From(new_owner);
            var to_retailerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); to_retailerAbi.From(to_retailer);

            var result = await base.CallApp(new List<object> { abiHandle, idAbi, new_ownerAbi, to_retailerAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> TransferProduct_Transactions(byte[] id, Algorand.Address new_owner, bool to_retailer, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 45, 82, 138, 66 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);
            var new_ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); new_ownerAbi.From(new_owner);
            var to_retailerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); to_retailerAbi.From(to_retailer);

            return await base.MakeTransactionList(new List<object> { abiHandle, idAbi, new_ownerAbi, to_retailerAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="id"> </param>
        public async Task MarkSold(byte[] id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 61, 136, 86, 160 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);

            var result = await base.CallApp(new List<object> { abiHandle, idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> MarkSold_Transactions(byte[] id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 61, 136, 86, 160 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);

            return await base.MakeTransactionList(new List<object> { abiHandle, idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="id"> </param>
        public async Task<Structs.GetProductReturn> GetProduct(byte[] id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 164, 106, 58, 21 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);

            var result = await base.SimApp(new List<object> { abiHandle, idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            return Structs.GetProductReturn.Parse(lastLogBytes.Skip(4).ToArray());

        }

        public async Task<List<Transaction>> GetProduct_Transactions(byte[] id, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 164, 106, 58, 21 };
            var idAbi = new AVM.ClientGenerator.ABI.ARC4.Types.FixedArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>(32, "byte"); idAbi.From(id);

            return await base.MakeTransactionList(new List<object> { abiHandle, idAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiUHJvZHVjdFJlZ2lzdHJ5IiwiZGVzYyI6IkFSQy00IHN1cHBseS1jaGFpbiByZWdpc3RyeSBzdG9yaW5nIGVhY2ggMzItYnl0ZSBwcm9kdWN0IElEIGluIGJveCBzdG9yYWdlLiIsIm5ldHdvcmtzIjp7fSwic3RydWN0cyI6eyJQcm9kdWN0UmVjb3JkIjpbeyJuYW1lIjoibmFtZSIsInR5cGUiOiJzdHJpbmcifSx7Im5hbWUiOiJiYXRjaF9pZCIsInR5cGUiOiJzdHJpbmcifSx7Im5hbWUiOiJtYW51ZmFjdHVyZXIiLCJ0eXBlIjoiYWRkcmVzcyJ9LHsibmFtZSI6Im93bmVyIiwidHlwZSI6ImFkZHJlc3MifSx7Im5hbWUiOiJzdGF0dXMiLCJ0eXBlIjoidWludDgifSx7Im5hbWUiOiJjcmVhdGVkX2F0IiwidHlwZSI6InVpbnQ2NCJ9XSwiR2V0UHJvZHVjdFJldHVybiI6W3sibmFtZSI6ImZpZWxkMCIsInR5cGUiOiJQcm9kdWN0UmVjb3JkIn0seyJuYW1lIjoiZmllbGQxIiwidHlwZSI6ImJvb2wifV19LCJNZXRob2RzIjpbeyJuYW1lIjoiY3JlYXRlX3Byb2R1Y3QiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoibmFtZSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiYmF0Y2hfaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W3sibmFtZSI6IlByb2R1Y3RSZWdpc3RlcmVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiaWQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJuYW1lIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiYmF0Y2hfaWQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoibWFudWZhY3R1cmVyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiY3JlYXRlZF9hdCIsImRlc2MiOm51bGx9XX1dLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6InRyYW5zZmVyX3Byb2R1Y3QiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6Im5ld19vd25lciIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYm9vbCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InRvX3JldGFpbGVyIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOlt7Im5hbWUiOiJQcm9kdWN0VHJhbnNmZXJyZWQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpZCIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJmcm9tX2FkZHIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoidG9fYWRkciIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ4Iiwic3RydWN0IjpudWxsLCJuYW1lIjoic3RhdHVzIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoidGltZXN0YW1wIiwiZGVzYyI6bnVsbH1dfV0sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoibWFya19zb2xkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiaWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W3sibmFtZSI6IlByb2R1Y3RTb2xkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiaWQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoic2VsbGVyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoidGltZXN0YW1wIiwiZGVzYyI6bnVsbH1dfV0sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoiZ2V0X3Byb2R1Y3QiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiIoKHN0cmluZyxzdHJpbmcsYWRkcmVzcyxhZGRyZXNzLHVpbnQ4LHVpbnQ2NCksYm9vbCkiLCJzdHJ1Y3QiOiJHZXRQcm9kdWN0UmV0dXJuIiwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6dHJ1ZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fV0sInN0YXRlIjp7InNjaGVtYSI6eyJnbG9iYWwiOnsiaW50cyI6MCwiYnl0ZXMiOjB9LCJsb2NhbCI6eyJpbnRzIjowLCJieXRlcyI6MH19LCJrZXlzIjp7Imdsb2JhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwia2V5IjoiIn0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwiYm94Ijp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifX0sIm1hcHMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJsb2NhbCI6eyJkZXNjIjpudWxsLCJrZXlUeXBlIjoiIiwidmFsdWVUeXBlIjoiIiwicHJlZml4IjpudWxsfSwiYm94Ijp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9fX0sImJhcmVBY3Rpb25zIjp7ImNyZWF0ZSI6WyJOb09wIl0sImNhbGwiOltdfSwic291cmNlSW5mbyI6eyJhcHByb3ZhbCI6eyJzb3VyY2VJbmZvIjpbeyJwYyI6WzEzMl0sImVycm9yTWVzc2FnZSI6IkJhdGNoIElEIGlzIHJlcXVpcmVkIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTIwXSwiZXJyb3JNZXNzYWdlIjoiSW52YWxpZCBwcm9kdWN0IElEIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjc4XSwiZXJyb3JNZXNzYWdlIjoiSW52YWxpZCByZWNpcGllbnQgYWRkcmVzcyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzExNF0sImVycm9yTWVzc2FnZSI6Ik9ubHkgY3JlYXRvciBjYW4gcmVnaXN0ZXIiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls0MjddLCJlcnJvck1lc3NhZ2UiOiJPbmx5IGN1cnJlbnQgb3duZXIgY2FuIG1hcmsgc29sZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzI2MV0sImVycm9yTWVzc2FnZSI6Ik9ubHkgY3VycmVudCBvd25lciBjYW4gdHJhbnNmZXIiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxMzldLCJlcnJvck1lc3NhZ2UiOiJQcm9kdWN0IGFscmVhZHkgcmVnaXN0ZXJlZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzI3Miw0MzhdLCJlcnJvck1lc3NhZ2UiOiJQcm9kdWN0IGFscmVhZHkgc29sZCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzI0OCw0MTRdLCJlcnJvck1lc3NhZ2UiOiJQcm9kdWN0IGRvZXMgbm90IGV4aXN0IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTI4XSwiZXJyb3JNZXNzYWdlIjoiUHJvZHVjdCBuYW1lIGlzIHJlcXVpcmVkIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNjYzXSwiZXJyb3JNZXNzYWdlIjoiY2hlY2sgc2VsZi5wcm9kdWN0cyBlbnRyeSBleGlzdHMiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyNTYsMjY3LDMzMSwzMzgsNDIyLDQzMyw0NzgsNDg1XSwiZXJyb3JNZXNzYWdlIjoiaW5kZXggb3V0IG9mIGJvdW5kcyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6Wzg0LDEwMV0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgYXJyYXkgbGVuZ3RoIGhlYWRlciIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzI0Ml0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBhcmM0LmJvb2wiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls5NCwxMDhdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC5keW5hbWljX2FycmF5PGFyYzQudWludDg+IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNzcsMjI2LDIzNCw0MDksNTUwXSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBudW1iZXIgb2YgYnl0ZXMgZm9yIGFyYzQuc3RhdGljX2FycmF5PGFyYzQudWludDgsIDMyPiIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH1dLCJwY09mZnNldE1ldGhvZCI6Im5vbmUifSwiY2xlYXIiOnsic291cmNlSW5mbyI6W10sInBjT2Zmc2V0TWV0aG9kIjoibm9uZSJ9fSwic291cmNlIjp7ImFwcHJvdmFsIjoiSTNCeVlXZHRZU0IyWlhKemFXOXVJREV4Q2lOd2NtRm5iV0VnZEhsd1pYUnlZV05ySUdaaGJITmxDZ292THlCaGJHZHZjSGt1WVhKak5DNUJVa00wUTI5dWRISmhZM1F1WVhCd2NtOTJZV3hmY0hKdlozSmhiU2dwSUMwK0lIVnBiblEyTkRvS2JXRnBiam9LSUNBZ0lHbHVkR05pYkc5amF5QXlJRE15SURjM0lERUtJQ0FnSUdKNWRHVmpZbXh2WTJzZ01IZ3dNRFJrSURCNE1EQUtJQ0FnSUM4dklHTnZiblJ5WVdOMGN5OXdjbTlrZFdOMFgzSmxaMmx6ZEhKNUxuQjVPalV5Q2lBZ0lDQXZMeUJqYkdGemN5QlFjbTlrZFdOMFVtVm5hWE4wY25rb1FWSkRORU52Ym5SeVlXTjBLVG9LSUNBZ0lIUjRiaUJPZFcxQmNIQkJjbWR6Q2lBZ0lDQmllaUJ0WVdsdVgxOWZZV3huYjNCNVgyUmxabUYxYkhSZlkzSmxZWFJsUURFekNpQWdJQ0IwZUc0Z1QyNURiMjF3YkdWMGFXOXVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUUtJQ0FnSUhSNGJpQkJjSEJzYVdOaGRHbHZia2xFQ2lBZ0lDQmhjM05sY25RS0lDQWdJSEIxYzJoaWVYUmxjM01nTUhnd1pqZzFNV013TlNBd2VESmtOVEk0WVRReUlEQjRNMlE0T0RVMllUQWdNSGhoTkRaaE0yRXhOU0F2THlCdFpYUm9iMlFnSW1OeVpXRjBaVjl3Y205a2RXTjBLR0o1ZEdWYk16SmRMSE4wY21sdVp5eHpkSEpwYm1jcGRtOXBaQ0lzSUcxbGRHaHZaQ0FpZEhKaGJuTm1aWEpmY0hKdlpIVmpkQ2hpZVhSbFd6TXlYU3hoWkdSeVpYTnpMR0p2YjJ3cGRtOXBaQ0lzSUcxbGRHaHZaQ0FpYldGeWExOXpiMnhrS0dKNWRHVmJNekpkS1hadmFXUWlMQ0J0WlhSb2IyUWdJbWRsZEY5d2NtOWtkV04wS0dKNWRHVmJNekpkS1Nnb2MzUnlhVzVuTEhOMGNtbHVaeXhoWkdSeVpYTnpMR0ZrWkhKbGMzTXNkV2x1ZERnc2RXbHVkRFkwS1N4aWIyOXNLU0lLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREFLSUNBZ0lHMWhkR05vSUdOeVpXRjBaVjl3Y205a2RXTjBJSFJ5WVc1elptVnlYM0J5YjJSMVkzUWdiV0Z5YTE5emIyeGtJR2RsZEY5d2NtOWtkV04wQ2lBZ0lDQmxjbklLQ20xaGFXNWZYMTloYkdkdmNIbGZaR1ZtWVhWc2RGOWpjbVZoZEdWQU1UTTZDaUFnSUNCMGVHNGdUMjVEYjIxd2JHVjBhVzl1Q2lBZ0lDQWhDaUFnSUNCMGVHNGdRWEJ3YkdsallYUnBiMjVKUkFvZ0lDQWdJUW9nSUNBZ0ppWUtJQ0FnSUhKbGRIVnliZ29LQ2k4dklHTnZiblJ5WVdOMGN5NXdjbTlrZFdOMFgzSmxaMmx6ZEhKNUxsQnliMlIxWTNSU1pXZHBjM1J5ZVM1amNtVmhkR1ZmY0hKdlpIVmpkRnR5YjNWMGFXNW5YU2dwSUMwK0lIWnZhV1E2Q21OeVpXRjBaVjl3Y205a2RXTjBPZ29nSUNBZ0x5OGdZMjl1ZEhKaFkzUnpMM0J5YjJSMVkzUmZjbVZuYVhOMGNua3VjSGs2TlRrS0lDQWdJQzh2SUVCaGNtTTBMbUZpYVcxbGRHaHZaQW9nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNUW9nSUNBZ1pIVndDaUFnSUNCc1pXNEtJQ0FnSUdsdWRHTmZNU0F2THlBek1nb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNXpkR0YwYVdOZllYSnlZWGs4WVhKak5DNTFhVzUwT0N3Z016SStDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXlDaUFnSUNCa2RYQUtJQ0FnSUhCMWMyaHBiblFnTUFvZ0lDQWdaWGgwY21GamRGOTFhVzUwTVRZZ0x5OGdiMjRnWlhKeWIzSTZJR2x1ZG1Gc2FXUWdZWEp5WVhrZ2JHVnVaM1JvSUdobFlXUmxjZ29nSUNBZ2FXNTBZMTh3SUM4dklESUtJQ0FnSUNzS0lDQWdJR1JwWnlBeENpQWdJQ0JzWlc0S0lDQWdJR1IxY0FvZ0lDQWdkVzVqYjNabGNpQXlDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMbVI1Ym1GdGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9ENEtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklETUtJQ0FnSUdSMWNBb2dJQ0FnY0hWemFHbHVkQ0F3Q2lBZ0lDQmxlSFJ5WVdOMFgzVnBiblF4TmlBdkx5QnZiaUJsY25KdmNqb2dhVzUyWVd4cFpDQmhjbkpoZVNCc1pXNW5kR2dnYUdWaFpHVnlDaUFnSUNCcGJuUmpYekFnTHk4Z01nb2dJQ0FnS3dvZ0lDQWdaR2xuSURFS0lDQWdJR3hsYmdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1a2VXNWhiV2xqWDJGeWNtRjVQR0Z5WXpRdWRXbHVkRGcrQ2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRvMk5nb2dJQ0FnTHk4Z1lYTnpaWEowSUZSNGJpNXpaVzVrWlhJZ1BUMGdSMnh2WW1Gc0xtTnlaV0YwYjNKZllXUmtjbVZ6Y3l3Z0lrOXViSGtnWTNKbFlYUnZjaUJqWVc0Z2NtVm5hWE4wWlhJaUNpQWdJQ0IwZUc0Z1UyVnVaR1Z5Q2lBZ0lDQm5iRzlpWVd3Z1EzSmxZWFJ2Y2tGa1pISmxjM01LSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z1QyNXNlU0JqY21WaGRHOXlJR05oYmlCeVpXZHBjM1JsY2dvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNCeWIyUjFZM1JmY21WbmFYTjBjbmt1Y0hrNk5qY0tJQ0FnSUM4dklHRnpjMlZ5ZENCcFpDNWllWFJsY3lBaFBTQnZjQzVpZW1WeWJ5Z3pNaWtzSUNKSmJuWmhiR2xrSUhCeWIyUjFZM1FnU1VRaUNpQWdJQ0JwYm5Salh6RWdMeThnTXpJS0lDQWdJR0o2WlhKdkNpQWdJQ0JrYVdjZ05Bb2dJQ0FnSVQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJKYm5aaGJHbGtJSEJ5YjJSMVkzUWdTVVFLSUNBZ0lDOHZJR052Ym5SeVlXTjBjeTl3Y205a2RXTjBYM0psWjJsemRISjVMbkI1T2pZNExUWTVDaUFnSUNBdkx5QWpJRUZTUXkwMElGTjBjbWx1WnlCbGJtTnZaR1Z6SUdFZ01pMWllWFJsSUdKcFp5MWxibVJwWVc0Z2JHVnVaM1JvSUhCeVpXWnBlQ0JpWldadmNtVWdWVlJHTFRnZ1lubDBaWE11Q2lBZ0lDQXZMeUJoYzNObGNuUWdibUZ0WlM1aWVYUmxjeUFoUFNCdmNDNWllbVZ5YnlneUtTd2dJbEJ5YjJSMVkzUWdibUZ0WlNCcGN5QnlaWEYxYVhKbFpDSUtJQ0FnSUdsdWRHTmZNQ0F2THlBeUNpQWdJQ0JpZW1WeWJ3b2dJQ0FnWkdsbklETUtJQ0FnSUdScFp5QXhDaUFnSUNBaFBRb2dJQ0FnWVhOelpYSjBJQzh2SUZCeWIyUjFZM1FnYm1GdFpTQnBjeUJ5WlhGMWFYSmxaQW9nSUNBZ0x5OGdZMjl1ZEhKaFkzUnpMM0J5YjJSMVkzUmZjbVZuYVhOMGNua3VjSGs2TnpBS0lDQWdJQzh2SUdGemMyVnlkQ0JpWVhSamFGOXBaQzVpZVhSbGN5QWhQU0J2Y0M1aWVtVnlieWd5S1N3Z0lrSmhkR05vSUVsRUlHbHpJSEpsY1hWcGNtVmtJZ29nSUNBZ1pHbG5JREVLSUNBZ0lDRTlDaUFnSUNCaGMzTmxjblFnTHk4Z1FtRjBZMmdnU1VRZ2FYTWdjbVZ4ZFdseVpXUUtJQ0FnSUM4dklHTnZiblJ5WVdOMGN5OXdjbTlrZFdOMFgzSmxaMmx6ZEhKNUxuQjVPamN4Q2lBZ0lDQXZMeUJoYzNObGNuUWdhV1FnYm05MElHbHVJSE5sYkdZdWNISnZaSFZqZEhNc0lDSlFjbTlrZFdOMElHRnNjbVZoWkhrZ2NtVm5hWE4wWlhKbFpDSUtJQ0FnSUdScFp5QXpDaUFnSUNCaWIzaGZiR1Z1Q2lBZ0lDQmlkWEo1SURFS0lDQWdJQ0VLSUNBZ0lHRnpjMlZ5ZENBdkx5QlFjbTlrZFdOMElHRnNjbVZoWkhrZ2NtVm5hWE4wWlhKbFpBb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzQnliMlIxWTNSZmNtVm5hWE4wY25rdWNIazZOek1LSUNBZ0lDOHZJR055WldGMGIzSmZZV1JrY2lBOUlHRnlZelF1UVdSa2NtVnpjeWhIYkc5aVlXd3VZM0psWVhSdmNsOWhaR1J5WlhOektRb2dJQ0FnWjJ4dlltRnNJRU55WldGMGIzSkJaR1J5WlhOekNpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUbzNOQW9nSUNBZ0x5OGdZM0psWVhSbFpGOWhkQ0E5SUdGeVl6UXVWVWx1ZERZMEtFZHNiMkpoYkM1c1lYUmxjM1JmZEdsdFpYTjBZVzF3S1FvZ0lDQWdaMnh2WW1Gc0lFeGhkR1Z6ZEZScGJXVnpkR0Z0Y0FvZ0lDQWdhWFJ2WWdvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNCeWIyUjFZM1JmY21WbmFYTjBjbmt1Y0hrNk56WXRPRE1LSUNBZ0lDOHZJSE5sYkdZdWNISnZaSFZqZEhOYmFXUmRJRDBnVUhKdlpIVmpkRkpsWTI5eVpDZ0tJQ0FnSUM4dklDQWdJQ0J1WVcxbFBXNWhiV1VzQ2lBZ0lDQXZMeUFnSUNBZ1ltRjBZMmhmYVdROVltRjBZMmhmYVdRc0NpQWdJQ0F2THlBZ0lDQWdiV0Z1ZFdaaFkzUjFjbVZ5UFdOeVpXRjBiM0pmWVdSa2Npd0tJQ0FnSUM4dklDQWdJQ0J2ZDI1bGNqMWpjbVZoZEc5eVgyRmtaSElzQ2lBZ0lDQXZMeUFnSUNBZ2MzUmhkSFZ6UFdGeVl6UXVWVWx1ZERnb1UxUkJWRlZUWDAxQlRsVkdRVU5VVlZKRlJDa3NDaUFnSUNBdkx5QWdJQ0FnWTNKbFlYUmxaRjloZEQxamNtVmhkR1ZrWDJGMExBb2dJQ0FnTHk4Z0tRb2dJQ0FnYVc1MFkxOHlJQzh2SURjM0NpQWdJQ0JrYVdjZ05Bb2dJQ0FnS3dvZ0lDQWdhWFJ2WWdvZ0lDQWdaWGgwY21GamRDQTJJRElLSUNBZ0lHSjVkR1ZqWHpBZ0x5OGdNSGd3TURSa0NpQWdJQ0J6ZDJGd0NpQWdJQ0JqYjI1allYUUtJQ0FnSUdScFp5QXlDaUFnSUNCamIyNWpZWFFLSUNBZ0lHUnBaeUF5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5d2NtOWtkV04wWDNKbFoybHpkSEo1TG5CNU9qZ3hDaUFnSUNBdkx5QnpkR0YwZFhNOVlYSmpOQzVWU1c1ME9DaFRWRUZVVlZOZlRVRk9WVVpCUTFSVlVrVkVLU3dLSUNBZ0lHSjVkR1ZqWHpFZ0x5OGdNSGd3TUFvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNCeWIyUjFZM1JmY21WbmFYTjBjbmt1Y0hrNk56WXRPRE1LSUNBZ0lDOHZJSE5sYkdZdWNISnZaSFZqZEhOYmFXUmRJRDBnVUhKdlpIVmpkRkpsWTI5eVpDZ0tJQ0FnSUM4dklDQWdJQ0J1WVcxbFBXNWhiV1VzQ2lBZ0lDQXZMeUFnSUNBZ1ltRjBZMmhmYVdROVltRjBZMmhmYVdRc0NpQWdJQ0F2THlBZ0lDQWdiV0Z1ZFdaaFkzUjFjbVZ5UFdOeVpXRjBiM0pmWVdSa2Npd0tJQ0FnSUM4dklDQWdJQ0J2ZDI1bGNqMWpjbVZoZEc5eVgyRmtaSElzQ2lBZ0lDQXZMeUFnSUNBZ2MzUmhkSFZ6UFdGeVl6UXVWVWx1ZERnb1UxUkJWRlZUWDAxQlRsVkdRVU5VVlZKRlJDa3NDaUFnSUNBdkx5QWdJQ0FnWTNKbFlYUmxaRjloZEQxamNtVmhkR1ZrWDJGMExBb2dJQ0FnTHk4Z0tRb2dJQ0FnWTI5dVkyRjBDaUFnSUNCa2FXY2dNUW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQmthV2NnTlFvZ0lDQWdZMjl1WTJGMENpQWdJQ0JrYVdjZ013b2dJQ0FnWTI5dVkyRjBDaUFnSUNCa2FXY2dOZ29nSUNBZ1ltOTRYMlJsYkFvZ0lDQWdjRzl3Q2lBZ0lDQmthV2NnTmdvZ0lDQWdjM2RoY0FvZ0lDQWdZbTk0WDNCMWRBb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzQnliMlIxWTNSZmNtVm5hWE4wY25rdWNIazZPRFl0T1RJS0lDQWdJQzh2SUZCeWIyUjFZM1JTWldkcGMzUmxjbVZrS0FvZ0lDQWdMeThnSUNBZ0lHbGtQV2xrTEFvZ0lDQWdMeThnSUNBZ0lHNWhiV1U5Ym1GdFpTd0tJQ0FnSUM4dklDQWdJQ0JpWVhSamFGOXBaRDFpWVhSamFGOXBaQ3dLSUNBZ0lDOHZJQ0FnSUNCdFlXNTFabUZqZEhWeVpYSTlZM0psWVhSdmNsOWhaR1J5TEFvZ0lDQWdMeThnSUNBZ0lHTnlaV0YwWldSZllYUTlZM0psWVhSbFpGOWhkQ3dLSUNBZ0lDOHZJQ2tLSUNBZ0lIVnVZMjkyWlhJZ05Rb2dJQ0FnY0hWemFHSjVkR1Z6SURCNE1EQTBZd29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQndkWE5vYVc1MElEYzJDaUFnSUNCMWJtTnZkbVZ5SURVS0lDQWdJQ3NLSUNBZ0lHbDBiMklLSUNBZ0lHVjRkSEpoWTNRZ05pQXlDaUFnSUNCamIyNWpZWFFLSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lDOHZJR052Ym5SeVlXTjBjeTl3Y205a2RXTjBYM0psWjJsemRISjVMbkI1T2pnMUxUa3pDaUFnSUNBdkx5QmhjbU0wTG1WdGFYUW9DaUFnSUNBdkx5QWdJQ0FnVUhKdlpIVmpkRkpsWjJsemRHVnlaV1FvQ2lBZ0lDQXZMeUFnSUNBZ0lDQWdJR2xrUFdsa0xBb2dJQ0FnTHk4Z0lDQWdJQ0FnSUNCdVlXMWxQVzVoYldVc0NpQWdJQ0F2THlBZ0lDQWdJQ0FnSUdKaGRHTm9YMmxrUFdKaGRHTm9YMmxrTEFvZ0lDQWdMeThnSUNBZ0lDQWdJQ0J0WVc1MVptRmpkSFZ5WlhJOVkzSmxZWFJ2Y2w5aFpHUnlMQW9nSUNBZ0x5OGdJQ0FnSUNBZ0lDQmpjbVZoZEdWa1gyRjBQV055WldGMFpXUmZZWFFzQ2lBZ0lDQXZMeUFnSUNBZ0tRb2dJQ0FnTHk4Z0tRb2dJQ0FnY0hWemFHSjVkR1Z6SURCNFpXTmlOVGd4TWpNZ0x5OGdiV1YwYUc5a0lDSlFjbTlrZFdOMFVtVm5hWE4wWlhKbFpDaGllWFJsV3pNeVhTeHpkSEpwYm1jc2MzUnlhVzVuTEdGa1pISmxjM01zZFdsdWREWTBLU0lLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdiRzluQ2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRvMU9Rb2dJQ0FnTHk4Z1FHRnlZelF1WVdKcGJXVjBhRzlrQ2lBZ0lDQnBiblJqWHpNZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdZMjl1ZEhKaFkzUnpMbkJ5YjJSMVkzUmZjbVZuYVhOMGNua3VVSEp2WkhWamRGSmxaMmx6ZEhKNUxuUnlZVzV6Wm1WeVgzQnliMlIxWTNSYmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncDBjbUZ1YzJabGNsOXdjbTlrZFdOME9nb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzQnliMlIxWTNSZmNtVm5hWE4wY25rdWNIazZPVFVLSUNBZ0lDOHZJRUJoY21NMExtRmlhVzFsZEdodlpBb2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1TQXZMeUF6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeUNpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdhVzUwWTE4eElDOHZJRE15Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG5OMFlYUnBZMTloY25KaGVUeGhjbU0wTG5WcGJuUTRMQ0F6TWo0S0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURNS0lDQWdJR1IxY0FvZ0lDQWdiR1Z1Q2lBZ0lDQnBiblJqWHpNZ0x5OGdNUW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVpYjI5c0NpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUb3hNRElLSUNBZ0lDOHZJR0Z6YzJWeWRDQnBaQ0JwYmlCelpXeG1MbkJ5YjJSMVkzUnpMQ0FpVUhKdlpIVmpkQ0JrYjJWeklHNXZkQ0JsZUdsemRDSUtJQ0FnSUdScFp5QXlDaUFnSUNCaWIzaGZiR1Z1Q2lBZ0lDQmlkWEo1SURFS0lDQWdJR0Z6YzJWeWRDQXZMeUJRY205a2RXTjBJR1J2WlhNZ2JtOTBJR1Y0YVhOMENpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUb3hNRFVLSUNBZ0lDOHZJR0Z6YzJWeWRDQlVlRzR1YzJWdVpHVnlJRDA5SUhCeWIyUjFZM1F1YjNkdVpYSXVibUYwYVhabExDQWlUMjVzZVNCamRYSnlaVzUwSUc5M2JtVnlJR05oYmlCMGNtRnVjMlpsY2lJS0lDQWdJSFI0YmlCVFpXNWtaWElLSUNBZ0lHUnBaeUF6Q2lBZ0lDQndkWE5vYVc1MElETTJDaUFnSUNCcGJuUmpYekVnTHk4Z016SUtJQ0FnSUdKdmVGOWxlSFJ5WVdOMElDOHZJRzl1SUdWeWNtOXlPaUJwYm1SbGVDQnZkWFFnYjJZZ1ltOTFibVJ6Q2lBZ0lDQnpkMkZ3Q2lBZ0lDQmthV2NnTVFvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QlBibXg1SUdOMWNuSmxiblFnYjNkdVpYSWdZMkZ1SUhSeVlXNXpabVZ5Q2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE1EWUtJQ0FnSUM4dklHRnpjMlZ5ZENCd2NtOWtkV04wTG5OMFlYUjFjeTVoYzE5MWFXNTBOalFvS1NBaFBTQlRWRUZVVlZOZlUwOU1SQ3dnSWxCeWIyUjFZM1FnWVd4eVpXRmtlU0J6YjJ4a0lnb2dJQ0FnWkdsbklETUtJQ0FnSUhCMWMyaHBiblFnTmpnS0lDQWdJR2x1ZEdOZk15QXZMeUF4Q2lBZ0lDQmliM2hmWlhoMGNtRmpkQ0F2THlCdmJpQmxjbkp2Y2pvZ2FXNWtaWGdnYjNWMElHOW1JR0p2ZFc1a2N3b2dJQ0FnWW5SdmFRb2dJQ0FnY0hWemFHbHVkQ0F6Q2lBZ0lDQWhQUW9nSUNBZ1lYTnpaWEowSUM4dklGQnliMlIxWTNRZ1lXeHlaV0ZrZVNCemIyeGtDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjSEp2WkhWamRGOXlaV2RwYzNSeWVTNXdlVG94TURjS0lDQWdJQzh2SUdGemMyVnlkQ0J1WlhkZmIzZHVaWEl1Ym1GMGFYWmxJQ0U5SUVkc2IySmhiQzU2WlhKdlgyRmtaSEpsYzNNc0lDSkpiblpoYkdsa0lISmxZMmx3YVdWdWRDQmhaR1J5WlhOeklnb2dJQ0FnWkdsbklESUtJQ0FnSUdkc2IySmhiQ0JhWlhKdlFXUmtjbVZ6Y3dvZ0lDQWdJVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QkpiblpoYkdsa0lISmxZMmx3YVdWdWRDQmhaR1J5WlhOekNpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUb3hNVEFLSUNBZ0lDOHZJRzVsZDE5emRHRjBkWE1nUFNCaGNtTTBMbFZKYm5RNEtGTlVRVlJWVTE5U1JWUkJTVXdnYVdZZ2RHOWZjbVYwWVdsc1pYSXVibUYwYVhabElHVnNjMlVnVTFSQlZGVlRYMGxPWDFSU1FVNVRTVlFwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQndkWE5vYVc1MElEQUtJQ0FnSUdkbGRHSnBkQW9nSUNBZ2NIVnphR0o1ZEdWemN5QXdlREF4SURCNE1ESUtJQ0FnSUhWdVkyOTJaWElnTWdvZ0lDQWdjMlZzWldOMENpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUb3hNVE1LSUNBZ0lDOHZJRzVoYldVOWNISnZaSFZqZEM1dVlXMWxMQW9nSUNBZ1pHbG5JRE1LSUNBZ0lHbHVkR05mTWlBdkx5QTNOd29nSUNBZ2FXNTBZMTh3SUM4dklESUtJQ0FnSUdKdmVGOWxlSFJ5WVdOMENpQWdJQ0JpZEc5cENpQWdJQ0JwYm5Salh6QWdMeThnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JRFFLSUNBZ0lHbHVkR05mTWlBdkx5QTNOd29nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JpYjNoZlpYaDBjbUZqZEFvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNCeWIyUjFZM1JmY21WbmFYTjBjbmt1Y0hrNk1URTBDaUFnSUNBdkx5QmlZWFJqYUY5cFpEMXdjbTlrZFdOMExtSmhkR05vWDJsa0xBb2dJQ0FnWkdsbklEUUtJQ0FnSUdsdWRHTmZNQ0F2THlBeUNpQWdJQ0JrZFhBS0lDQWdJR0p2ZUY5bGVIUnlZV04wQ2lBZ0lDQmlkRzlwQ2lBZ0lDQmthV2NnTlFvZ0lDQWdaR2xuSURFS0lDQWdJR2x1ZEdOZk1DQXZMeUF5Q2lBZ0lDQmliM2hmWlhoMGNtRmpkQW9nSUNBZ1luUnZhUW9nSUNBZ2FXNTBZMTh3SUM4dklESUtJQ0FnSUNzS0lDQWdJR1JwWnlBMkNpQWdJQ0JqYjNabGNpQXlDaUFnSUNCaWIzaGZaWGgwY21GamRBb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzQnliMlIxWTNSZmNtVm5hWE4wY25rdWNIazZNVEUxQ2lBZ0lDQXZMeUJ0WVc1MVptRmpkSFZ5WlhJOWNISnZaSFZqZEM1dFlXNTFabUZqZEhWeVpYSXNDaUFnSUNCa2FXY2dOUW9nSUNBZ2NIVnphR2x1ZENBMENpQWdJQ0JwYm5Salh6RWdMeThnTXpJS0lDQWdJR0p2ZUY5bGVIUnlZV04wSUM4dklHOXVJR1Z5Y205eU9pQnBibVJsZUNCdmRYUWdiMllnWW05MWJtUnpDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjSEp2WkhWamRGOXlaV2RwYzNSeWVTNXdlVG94TVRnS0lDQWdJQzh2SUdOeVpXRjBaV1JmWVhROWNISnZaSFZqZEM1amNtVmhkR1ZrWDJGMExBb2dJQ0FnWkdsbklEWUtJQ0FnSUhCMWMyaHBiblJ6SURZNUlEZ0tJQ0FnSUdKdmVGOWxlSFJ5WVdOMElDOHZJRzl1SUdWeWNtOXlPaUJwYm1SbGVDQnZkWFFnYjJZZ1ltOTFibVJ6Q2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE1USXRNVEU1Q2lBZ0lDQXZMeUJ6Wld4bUxuQnliMlIxWTNSelcybGtYU0E5SUZCeWIyUjFZM1JTWldOdmNtUW9DaUFnSUNBdkx5QWdJQ0FnYm1GdFpUMXdjbTlrZFdOMExtNWhiV1VzQ2lBZ0lDQXZMeUFnSUNBZ1ltRjBZMmhmYVdROWNISnZaSFZqZEM1aVlYUmphRjlwWkN3S0lDQWdJQzh2SUNBZ0lDQnRZVzUxWm1GamRIVnlaWEk5Y0hKdlpIVmpkQzV0WVc1MVptRmpkSFZ5WlhJc0NpQWdJQ0F2THlBZ0lDQWdiM2R1WlhJOWJtVjNYMjkzYm1WeUxBb2dJQ0FnTHk4Z0lDQWdJSE4wWVhSMWN6MXVaWGRmYzNSaGRIVnpMQW9nSUNBZ0x5OGdJQ0FnSUdOeVpXRjBaV1JmWVhROWNISnZaSFZqZEM1amNtVmhkR1ZrWDJGMExBb2dJQ0FnTHk4Z0tRb2dJQ0FnWkdsbklETUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHlJQzh2SURjM0NpQWdJQ0FyQ2lBZ0lDQnBkRzlpQ2lBZ0lDQmxlSFJ5WVdOMElEWWdNZ29nSUNBZ1lubDBaV05mTUNBdkx5QXdlREF3TkdRS0lDQWdJSE4zWVhBS0lDQWdJR052Ym1OaGRBb2dJQ0FnZFc1amIzWmxjaUF5Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR1JwWnlBMkNpQWdJQ0JqYjI1allYUUtJQ0FnSUdScFp5QTBDaUFnSUNCamIyNWpZWFFLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdkVzVqYjNabGNpQXlDaUFnSUNCamIyNWpZWFFLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdaR2xuSURRS0lDQWdJR0p2ZUY5a1pXd0tJQ0FnSUhCdmNBb2dJQ0FnWkdsbklEUUtJQ0FnSUhOM1lYQUtJQ0FnSUdKdmVGOXdkWFFLSUNBZ0lDOHZJR052Ym5SeVlXTjBjeTl3Y205a2RXTjBYM0psWjJsemRISjVMbkI1T2pFeU53b2dJQ0FnTHk4Z2RHbHRaWE4wWVcxd1BXRnlZelF1VlVsdWREWTBLRWRzYjJKaGJDNXNZWFJsYzNSZmRHbHRaWE4wWVcxd0tTd0tJQ0FnSUdkc2IySmhiQ0JNWVhSbGMzUlVhVzFsYzNSaGJYQUtJQ0FnSUdsMGIySUtJQ0FnSUM4dklHTnZiblJ5WVdOMGN5OXdjbTlrZFdOMFgzSmxaMmx6ZEhKNUxuQjVPakV5TWkweE1qZ0tJQ0FnSUM4dklGQnliMlIxWTNSVWNtRnVjMlpsY25KbFpDZ0tJQ0FnSUM4dklDQWdJQ0JwWkQxcFpDd0tJQ0FnSUM4dklDQWdJQ0JtY205dFgyRmtaSEk5Y0hKbGRtbHZkWE5mYjNkdVpYSXNDaUFnSUNBdkx5QWdJQ0FnZEc5ZllXUmtjajF1WlhkZmIzZHVaWElzQ2lBZ0lDQXZMeUFnSUNBZ2MzUmhkSFZ6UFc1bGQxOXpkR0YwZFhNc0NpQWdJQ0F2THlBZ0lDQWdkR2x0WlhOMFlXMXdQV0Z5WXpRdVZVbHVkRFkwS0Vkc2IySmhiQzVzWVhSbGMzUmZkR2x0WlhOMFlXMXdLU3dLSUNBZ0lDOHZJQ2tLSUNBZ0lIVnVZMjkyWlhJZ05Bb2dJQ0FnZFc1amIzWmxjaUF6Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSFZ1WTI5MlpYSWdNd29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQjFibU52ZG1WeUlESUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ2MzZGhjQW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE1qRXRNVEk1Q2lBZ0lDQXZMeUJoY21NMExtVnRhWFFvQ2lBZ0lDQXZMeUFnSUNBZ1VISnZaSFZqZEZSeVlXNXpabVZ5Y21Wa0tBb2dJQ0FnTHk4Z0lDQWdJQ0FnSUNCcFpEMXBaQ3dLSUNBZ0lDOHZJQ0FnSUNBZ0lDQWdabkp2YlY5aFpHUnlQWEJ5WlhacGIzVnpYMjkzYm1WeUxBb2dJQ0FnTHk4Z0lDQWdJQ0FnSUNCMGIxOWhaR1J5UFc1bGQxOXZkMjVsY2l3S0lDQWdJQzh2SUNBZ0lDQWdJQ0FnYzNSaGRIVnpQVzVsZDE5emRHRjBkWE1zQ2lBZ0lDQXZMeUFnSUNBZ0lDQWdJSFJwYldWemRHRnRjRDFoY21NMExsVkpiblEyTkNoSGJHOWlZV3d1YkdGMFpYTjBYM1JwYldWemRHRnRjQ2tzQ2lBZ0lDQXZMeUFnSUNBZ0tRb2dJQ0FnTHk4Z0tRb2dJQ0FnY0hWemFHSjVkR1Z6SURCNE0yRmpORGMzTXpJZ0x5OGdiV1YwYUc5a0lDSlFjbTlrZFdOMFZISmhibk5tWlhKeVpXUW9ZbmwwWlZzek1sMHNZV1JrY21WemN5eGhaR1J5WlhOekxIVnBiblE0TEhWcGJuUTJOQ2tpQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR3h2WndvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNCeWIyUjFZM1JmY21WbmFYTjBjbmt1Y0hrNk9UVUtJQ0FnSUM4dklFQmhjbU0wTG1GaWFXMWxkR2h2WkFvZ0lDQWdhVzUwWTE4eklDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS0NpOHZJR052Ym5SeVlXTjBjeTV3Y205a2RXTjBYM0psWjJsemRISjVMbEJ5YjJSMVkzUlNaV2RwYzNSeWVTNXRZWEpyWDNOdmJHUmJjbTkxZEdsdVoxMG9LU0F0UGlCMmIybGtPZ3B0WVhKclgzTnZiR1E2Q2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE16RUtJQ0FnSUM4dklFQmhjbU0wTG1GaWFXMWxkR2h2WkFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTVNBdkx5QXpNZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzV6ZEdGMGFXTmZZWEp5WVhrOFlYSmpOQzUxYVc1ME9Dd2dNekkrQ2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE16TUtJQ0FnSUM4dklHRnpjMlZ5ZENCcFpDQnBiaUJ6Wld4bUxuQnliMlIxWTNSekxDQWlVSEp2WkhWamRDQmtiMlZ6SUc1dmRDQmxlR2x6ZENJS0lDQWdJR1IxY0FvZ0lDQWdZbTk0WDJ4bGJnb2dJQ0FnWW5WeWVTQXhDaUFnSUNCaGMzTmxjblFnTHk4Z1VISnZaSFZqZENCa2IyVnpJRzV2ZENCbGVHbHpkQW9nSUNBZ0x5OGdZMjl1ZEhKaFkzUnpMM0J5YjJSMVkzUmZjbVZuYVhOMGNua3VjSGs2TVRNMkNpQWdJQ0F2THlCaGMzTmxjblFnVkhodUxuTmxibVJsY2lBOVBTQndjbTlrZFdOMExtOTNibVZ5TG01aGRHbDJaU3dnSWs5dWJIa2dZM1Z5Y21WdWRDQnZkMjVsY2lCallXNGdiV0Z5YXlCemIyeGtJZ29nSUNBZ2RIaHVJRk5sYm1SbGNnb2dJQ0FnWkdsbklERUtJQ0FnSUhCMWMyaHBiblFnTXpZS0lDQWdJR2x1ZEdOZk1TQXZMeUF6TWdvZ0lDQWdZbTk0WDJWNGRISmhZM1FnTHk4Z2IyNGdaWEp5YjNJNklHbHVaR1Y0SUc5MWRDQnZaaUJpYjNWdVpITUtJQ0FnSUhOM1lYQUtJQ0FnSUdScFp5QXhDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUU5dWJIa2dZM1Z5Y21WdWRDQnZkMjVsY2lCallXNGdiV0Z5YXlCemIyeGtDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjSEp2WkhWamRGOXlaV2RwYzNSeWVTNXdlVG94TXpjS0lDQWdJQzh2SUdGemMyVnlkQ0J3Y205a2RXTjBMbk4wWVhSMWN5NWhjMTkxYVc1ME5qUW9LU0FoUFNCVFZFRlVWVk5mVTA5TVJDd2dJbEJ5YjJSMVkzUWdZV3h5WldGa2VTQnpiMnhrSWdvZ0lDQWdaR2xuSURFS0lDQWdJSEIxYzJocGJuUWdOamdLSUNBZ0lHbHVkR05mTXlBdkx5QXhDaUFnSUNCaWIzaGZaWGgwY21GamRDQXZMeUJ2YmlCbGNuSnZjam9nYVc1a1pYZ2diM1YwSUc5bUlHSnZkVzVrY3dvZ0lDQWdZblJ2YVFvZ0lDQWdjSFZ6YUdsdWRDQXpDaUFnSUNBaFBRb2dJQ0FnWVhOelpYSjBJQzh2SUZCeWIyUjFZM1FnWVd4eVpXRmtlU0J6YjJ4a0NpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUb3hOREFLSUNBZ0lDOHZJRzVoYldVOWNISnZaSFZqZEM1dVlXMWxMQW9nSUNBZ1pHbG5JREVLSUNBZ0lHbHVkR05mTWlBdkx5QTNOd29nSUNBZ2FXNTBZMTh3SUM4dklESUtJQ0FnSUdKdmVGOWxlSFJ5WVdOMENpQWdJQ0JpZEc5cENpQWdJQ0JwYm5Salh6QWdMeThnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JRElLSUNBZ0lHbHVkR05mTWlBdkx5QTNOd29nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JpYjNoZlpYaDBjbUZqZEFvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNCeWIyUjFZM1JmY21WbmFYTjBjbmt1Y0hrNk1UUXhDaUFnSUNBdkx5QmlZWFJqYUY5cFpEMXdjbTlrZFdOMExtSmhkR05vWDJsa0xBb2dJQ0FnWkdsbklESUtJQ0FnSUdsdWRHTmZNQ0F2THlBeUNpQWdJQ0JrZFhBS0lDQWdJR0p2ZUY5bGVIUnlZV04wQ2lBZ0lDQmlkRzlwQ2lBZ0lDQmthV2NnTXdvZ0lDQWdaR2xuSURFS0lDQWdJR2x1ZEdOZk1DQXZMeUF5Q2lBZ0lDQmliM2hmWlhoMGNtRmpkQW9nSUNBZ1luUnZhUW9nSUNBZ2FXNTBZMTh3SUM4dklESUtJQ0FnSUNzS0lDQWdJR1JwWnlBMENpQWdJQ0JqYjNabGNpQXlDaUFnSUNCaWIzaGZaWGgwY21GamRBb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzQnliMlIxWTNSZmNtVm5hWE4wY25rdWNIazZNVFF5Q2lBZ0lDQXZMeUJ0WVc1MVptRmpkSFZ5WlhJOWNISnZaSFZqZEM1dFlXNTFabUZqZEhWeVpYSXNDaUFnSUNCa2FXY2dNd29nSUNBZ2NIVnphR2x1ZENBMENpQWdJQ0JwYm5Salh6RWdMeThnTXpJS0lDQWdJR0p2ZUY5bGVIUnlZV04wSUM4dklHOXVJR1Z5Y205eU9pQnBibVJsZUNCdmRYUWdiMllnWW05MWJtUnpDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjSEp2WkhWamRGOXlaV2RwYzNSeWVTNXdlVG94TkRVS0lDQWdJQzh2SUdOeVpXRjBaV1JmWVhROWNISnZaSFZqZEM1amNtVmhkR1ZrWDJGMExBb2dJQ0FnWkdsbklEUUtJQ0FnSUhCMWMyaHBiblJ6SURZNUlEZ0tJQ0FnSUdKdmVGOWxlSFJ5WVdOMElDOHZJRzl1SUdWeWNtOXlPaUJwYm1SbGVDQnZkWFFnYjJZZ1ltOTFibVJ6Q2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE16a3RNVFEyQ2lBZ0lDQXZMeUJ6Wld4bUxuQnliMlIxWTNSelcybGtYU0E5SUZCeWIyUjFZM1JTWldOdmNtUW9DaUFnSUNBdkx5QWdJQ0FnYm1GdFpUMXdjbTlrZFdOMExtNWhiV1VzQ2lBZ0lDQXZMeUFnSUNBZ1ltRjBZMmhmYVdROWNISnZaSFZqZEM1aVlYUmphRjlwWkN3S0lDQWdJQzh2SUNBZ0lDQnRZVzUxWm1GamRIVnlaWEk5Y0hKdlpIVmpkQzV0WVc1MVptRmpkSFZ5WlhJc0NpQWdJQ0F2THlBZ0lDQWdiM2R1WlhJOWNISnZaSFZqZEM1dmQyNWxjaXdLSUNBZ0lDOHZJQ0FnSUNCemRHRjBkWE05WVhKak5DNVZTVzUwT0NoVFZFRlVWVk5mVTA5TVJDa3NDaUFnSUNBdkx5QWdJQ0FnWTNKbFlYUmxaRjloZEQxd2NtOWtkV04wTG1OeVpXRjBaV1JmWVhRc0NpQWdJQ0F2THlBcENpQWdJQ0JrYVdjZ013b2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6SWdMeThnTnpjS0lDQWdJQ3NLSUNBZ0lHbDBiMklLSUNBZ0lHVjRkSEpoWTNRZ05pQXlDaUFnSUNCaWVYUmxZMTh3SUM4dklEQjRNREEwWkFvZ0lDQWdjM2RoY0FvZ0lDQWdZMjl1WTJGMENpQWdJQ0IxYm1OdmRtVnlJRElLSUNBZ0lHTnZibU5oZEFvZ0lDQWdaR2xuSURRS0lDQWdJR052Ym1OaGRBb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzQnliMlIxWTNSZmNtVm5hWE4wY25rdWNIazZNVFEwQ2lBZ0lDQXZMeUJ6ZEdGMGRYTTlZWEpqTkM1VlNXNTBPQ2hUVkVGVVZWTmZVMDlNUkNrc0NpQWdJQ0J3ZFhOb1lubDBaWE1nTUhnd013b2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzQnliMlIxWTNSZmNtVm5hWE4wY25rdWNIazZNVE01TFRFME5nb2dJQ0FnTHk4Z2MyVnNaaTV3Y205a2RXTjBjMXRwWkYwZ1BTQlFjbTlrZFdOMFVtVmpiM0prS0FvZ0lDQWdMeThnSUNBZ0lHNWhiV1U5Y0hKdlpIVmpkQzV1WVcxbExBb2dJQ0FnTHk4Z0lDQWdJR0poZEdOb1gybGtQWEJ5YjJSMVkzUXVZbUYwWTJoZmFXUXNDaUFnSUNBdkx5QWdJQ0FnYldGdWRXWmhZM1IxY21WeVBYQnliMlIxWTNRdWJXRnVkV1poWTNSMWNtVnlMQW9nSUNBZ0x5OGdJQ0FnSUc5M2JtVnlQWEJ5YjJSMVkzUXViM2R1WlhJc0NpQWdJQ0F2THlBZ0lDQWdjM1JoZEhWelBXRnlZelF1VlVsdWREZ29VMVJCVkZWVFgxTlBURVFwTEFvZ0lDQWdMeThnSUNBZ0lHTnlaV0YwWldSZllYUTljSEp2WkhWamRDNWpjbVZoZEdWa1gyRjBMQW9nSUNBZ0x5OGdLUW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJSFZ1WTI5MlpYSWdNZ29nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR1JwWnlBeUNpQWdJQ0JpYjNoZlpHVnNDaUFnSUNCd2IzQUtJQ0FnSUdScFp5QXlDaUFnSUNCemQyRndDaUFnSUNCaWIzaGZjSFYwQ2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE5USUtJQ0FnSUM4dklIUnBiV1Z6ZEdGdGNEMWhjbU0wTGxWSmJuUTJOQ2hIYkc5aVlXd3ViR0YwWlhOMFgzUnBiV1Z6ZEdGdGNDa3NDaUFnSUNCbmJHOWlZV3dnVEdGMFpYTjBWR2x0WlhOMFlXMXdDaUFnSUNCcGRHOWlDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjSEp2WkhWamRGOXlaV2RwYzNSeWVTNXdlVG94TkRrdE1UVXpDaUFnSUNBdkx5QlFjbTlrZFdOMFUyOXNaQ2dLSUNBZ0lDOHZJQ0FnSUNCcFpEMXBaQ3dLSUNBZ0lDOHZJQ0FnSUNCelpXeHNaWEk5Y0hKdlpIVmpkQzV2ZDI1bGNpd0tJQ0FnSUM4dklDQWdJQ0IwYVcxbGMzUmhiWEE5WVhKak5DNVZTVzUwTmpRb1IyeHZZbUZzTG14aGRHVnpkRjkwYVcxbGMzUmhiWEFwTEFvZ0lDQWdMeThnS1FvZ0lDQWdZMjkyWlhJZ01nb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lDOHZJR052Ym5SeVlXTjBjeTl3Y205a2RXTjBYM0psWjJsemRISjVMbkI1T2pFME9DMHhOVFFLSUNBZ0lDOHZJR0Z5WXpRdVpXMXBkQ2dLSUNBZ0lDOHZJQ0FnSUNCUWNtOWtkV04wVTI5c1pDZ0tJQ0FnSUM4dklDQWdJQ0FnSUNBZ2FXUTlhV1FzQ2lBZ0lDQXZMeUFnSUNBZ0lDQWdJSE5sYkd4bGNqMXdjbTlrZFdOMExtOTNibVZ5TEFvZ0lDQWdMeThnSUNBZ0lDQWdJQ0IwYVcxbGMzUmhiWEE5WVhKak5DNVZTVzUwTmpRb1IyeHZZbUZzTG14aGRHVnpkRjkwYVcxbGMzUmhiWEFwTEFvZ0lDQWdMeThnSUNBZ0lDa0tJQ0FnSUM4dklDa0tJQ0FnSUhCMWMyaGllWFJsY3lBd2VHRmxNMk15TTJZNUlDOHZJRzFsZEdodlpDQWlVSEp2WkhWamRGTnZiR1FvWW5sMFpWc3pNbDBzWVdSa2NtVnpjeXgxYVc1ME5qUXBJZ29nSUNBZ2MzZGhjQW9nSUNBZ1kyOXVZMkYwQ2lBZ0lDQnNiMmNLSUNBZ0lDOHZJR052Ym5SeVlXTjBjeTl3Y205a2RXTjBYM0psWjJsemRISjVMbkI1T2pFek1Rb2dJQ0FnTHk4Z1FHRnlZelF1WVdKcGJXVjBhRzlrQ2lBZ0lDQnBiblJqWHpNZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdZMjl1ZEhKaFkzUnpMbkJ5YjJSMVkzUmZjbVZuYVhOMGNua3VVSEp2WkhWamRGSmxaMmx6ZEhKNUxtZGxkRjl3Y205a2RXTjBXM0p2ZFhScGJtZGRLQ2tnTFQ0Z2RtOXBaRG9LWjJWMFgzQnliMlIxWTNRNkNpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUb3hOVFlLSUNBZ0lDOHZJRUJoY21NMExtRmlhVzFsZEdodlpDaHlaV0ZrYjI1c2VUMVVjblZsS1FvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTVFvZ0lDQWdaSFZ3YmlBeUNpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1TQXZMeUF6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmNISnZaSFZqZEY5eVpXZHBjM1J5ZVM1d2VUb3hOVGdLSUNBZ0lDOHZJR2xtSUdsa0lHNXZkQ0JwYmlCelpXeG1MbkJ5YjJSMVkzUnpPZ29nSUNBZ1ltOTRYMnhsYmdvZ0lDQWdZblZ5ZVNBeENpQWdJQ0JpYm5vZ1oyVjBYM0J5YjJSMVkzUmZZV1owWlhKZmFXWmZaV3h6WlVBekNpQWdJQ0J3YjNBS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5d2NtOWtkV04wWDNKbFoybHpkSEo1TG5CNU9qRTJOd29nSUNBZ0x5OGdjbVYwZFhKdUlHVnRjSFI1TG1OdmNIa29LU3dnWVhKak5DNUNiMjlzS0VaaGJITmxLUW9nSUNBZ1lubDBaV05mTVNBdkx5QXdlREF3Q2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12Y0hKdlpIVmpkRjl5WldkcGMzUnllUzV3ZVRveE5Ua3RNVFkyQ2lBZ0lDQXZMeUJsYlhCMGVTQTlJRkJ5YjJSMVkzUlNaV052Y21Rb0NpQWdJQ0F2THlBZ0lDQWdibUZ0WlQxaGNtTTBMbE4wY21sdVp5Z2lJaWtzQ2lBZ0lDQXZMeUFnSUNBZ1ltRjBZMmhmYVdROVlYSmpOQzVUZEhKcGJtY29JaUlwTEFvZ0lDQWdMeThnSUNBZ0lHMWhiblZtWVdOMGRYSmxjajFoY21NMExrRmtaSEpsYzNNb1IyeHZZbUZzTG5wbGNtOWZZV1JrY21WemN5a3NDaUFnSUNBdkx5QWdJQ0FnYjNkdVpYSTlZWEpqTkM1QlpHUnlaWE56S0Vkc2IySmhiQzU2WlhKdlgyRmtaSEpsYzNNcExBb2dJQ0FnTHk4Z0lDQWdJSE4wWVhSMWN6MWhjbU0wTGxWSmJuUTRLREFwTEFvZ0lDQWdMeThnSUNBZ0lHTnlaV0YwWldSZllYUTlZWEpqTkM1VlNXNTBOalFvTUNrc0NpQWdJQ0F2THlBcENpQWdJQ0J3ZFhOb1lubDBaWE1nWW1GelpUTXlLRUZDUjFGQlZGbEJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVGQlFVRkJRVUZCUVVFcENncG5aWFJmY0hKdlpIVmpkRjloWm5SbGNsOXBibXhwYm1Wa1gyTnZiblJ5WVdOMGN5NXdjbTlrZFdOMFgzSmxaMmx6ZEhKNUxsQnliMlIxWTNSU1pXZHBjM1J5ZVM1blpYUmZjSEp2WkhWamRFQTBPZ29nSUNBZ0x5OGdZMjl1ZEhKaFkzUnpMM0J5YjJSMVkzUmZjbVZuYVhOMGNua3VjSGs2TVRVMkNpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFvY21WaFpHOXViSGs5VkhKMVpTa0tJQ0FnSUhCMWMyaGllWFJsY3lBd2VEQXdNRE1LSUNBZ0lIVnVZMjkyWlhJZ01nb2dJQ0FnWTI5dVkyRjBDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lIQjFjMmhpZVhSbGN5QXdlREUxTVdZM1l6YzFDaUFnSUNCemQyRndDaUFnSUNCamIyNWpZWFFLSUNBZ0lHeHZad29nSUNBZ2FXNTBZMTh6SUM4dklERUtJQ0FnSUhKbGRIVnliZ29LWjJWMFgzQnliMlIxWTNSZllXWjBaWEpmYVdaZlpXeHpaVUF6T2dvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNCeWIyUjFZM1JmY21WbmFYTjBjbmt1Y0hrNk1UWTVDaUFnSUNBdkx5QnlaWFIxY200Z2MyVnNaaTV3Y205a2RXTjBjMXRwWkYwdVkyOXdlU2dwTENCaGNtTTBMa0p2YjJ3b1ZISjFaU2tLSUNBZ0lHSnZlRjluWlhRS0lDQWdJR0Z6YzJWeWRDQXZMeUJqYUdWamF5QnpaV3htTG5CeWIyUjFZM1J6SUdWdWRISjVJR1Y0YVhOMGN3b2dJQ0FnY0hWemFHSjVkR1Z6SURCNE9EQUtJQ0FnSUhOM1lYQUtJQ0FnSUM4dklHTnZiblJ5WVdOMGN5OXdjbTlrZFdOMFgzSmxaMmx6ZEhKNUxuQjVPakUxTmdvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtLSEpsWVdSdmJteDVQVlJ5ZFdVcENpQWdJQ0JpSUdkbGRGOXdjbTlrZFdOMFgyRm1kR1Z5WDJsdWJHbHVaV1JmWTI5dWRISmhZM1J6TG5CeWIyUjFZM1JmY21WbmFYTjBjbmt1VUhKdlpIVmpkRkpsWjJsemRISjVMbWRsZEY5d2NtOWtkV04wUURRSyIsImNsZWFyIjoiSTNCeVlXZHRZU0IyWlhKemFXOXVJREV4Q2lOd2NtRm5iV0VnZEhsd1pYUnlZV05ySUdaaGJITmxDZ292THlCaGJHZHZjSGt1WVhKak5DNUJVa00wUTI5dWRISmhZM1F1WTJ4bFlYSmZjM1JoZEdWZmNISnZaM0poYlNncElDMCtJSFZwYm5RMk5Eb0tiV0ZwYmpvS0lDQWdJSEIxYzJocGJuUWdNUW9nSUNBZ2NtVjBkWEp1Q2c9PSJ9LCJieXRlQ29kZSI6eyJhcHByb3ZhbCI6IkN5QUVBaUJOQVNZQ0FnQk5BUUF4RzBFQUt6RVpGRVF4R0VTQ0JBUVBoUndGQkMxU2lrSUVQWWhXb0FTa2Fqb1ZOaG9BamdRQUNRQ2VBVlVCNFFBeEdSUXhHQlFRUXpZYUFVa1ZJeEpFTmhvQ1NZRUFXU0lJU3dFVlNVOENFa1EyR2dOSmdRQlpJZ2hMQVJVU1JERUFNZ2tTUkNPdlN3UVRSQ0t2U3dOTEFSTkVTd0VUUkVzRHZVVUJGRVF5Q1RJSEZpUkxCQWdXVndZQ0tFeFFTd0pRU3dKUUtWQkxBVkJMQlZCTEExQkxCcnhJU3daTXYwOEZnQUlBVEZDQlRFOEZDQlpYQmdKUVR3SlFURkJQQWxCTVVJQUU3TFdCSTB4UXNDVkROaG9CU1JVakVrUTJHZ0pKRlNNU1JEWWFBMGtWSlJKRVN3SzlSUUZFTVFCTEE0RWtJN3BNU3dFU1JFc0RnVVFsdWhlQkF4TkVTd0l5QXhORVRJRUFVNElDQVFFQkFrOENUVXNESkNLNkZ5SUlTd1FrVHdLNlN3UWlTYm9YU3dWTEFTSzZGeUlJU3daT0FycExCWUVFSTdwTEJvTUNSUWk2U3dNVkpBZ1dWd1lDS0V4UVR3SlFTd1pRU3dSUVRGQlBBbEJNVUVzRXZFaExCRXkvTWdjV1R3UlBBMUJQQTFCUEFsQk1VSUFFT3NSM01reFFzQ1ZETmhvQlNSVWpFa1JKdlVVQlJERUFTd0dCSkNPNlRFc0JFa1JMQVlGRUpib1hnUU1UUkVzQkpDSzZGeUlJU3dJa1R3SzZTd0lpU2JvWFN3TkxBU0s2RnlJSVN3Uk9BcnBMQTRFRUk3cExCSU1DUlFpNlN3TVZKQWdXVndZQ0tFeFFUd0pRU3dSUWdBRURVRXhRVHdKUVRGQkxBcnhJU3dKTXZ6SUhGazRDVUV4UWdBU3VQQ1A1VEZDd0pVTTJHZ0ZIQWhVakVrUzlSUUZBQUdsSUtZQlJBRTBBVHdBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFnQUlBQTA4Q1VFeFFnQVFWSDN4MVRGQ3dKVU8rUklBQmdFeEMvK009IiwiY2xlYXIiOiJDNEVCUXc9PSJ9LCJjb21waWxlckluZm8iOnsiY29tcGlsZXIiOiJwdXlhIiwiY29tcGlsZXJWZXJzaW9uIjp7Im1ham9yIjo1LCJtaW5vciI6MTAsInBhdGNoIjoxLCJjb21taXRIYXNoIjpudWxsfX0sImV2ZW50cyI6W3sibmFtZSI6IlByb2R1Y3RSZWdpc3RlcmVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiaWQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJuYW1lIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoiYmF0Y2hfaWQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoibWFudWZhY3R1cmVyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoiY3JlYXRlZF9hdCIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiUHJvZHVjdFRyYW5zZmVycmVkIiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6ImJ5dGVbMzJdIiwic3RydWN0IjpudWxsLCJuYW1lIjoiaWQiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZnJvbV9hZGRyIiwiZGVzYyI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6InRvX2FkZHIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50OCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InN0YXR1cyIsImRlc2MiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InRpbWVzdGFtcCIsImRlc2MiOm51bGx9XX0seyJuYW1lIjoiUHJvZHVjdFNvbGQiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoiYnl0ZVszMl0iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJpZCIsImRlc2MiOm51bGx9LHsidHlwZSI6ImFkZHJlc3MiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJzZWxsZXIiLCJkZXNjIjpudWxsfSx7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJ0aW1lc3RhbXAiLCJkZXNjIjpudWxsfV19XSwidGVtcGxhdGVWYXJpYWJsZXMiOnt9LCJzY3JhdGNoVmFyaWFibGVzIjp7fX0=";
    }

}

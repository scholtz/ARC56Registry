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

namespace Arc56.Generated.akita_protocol.akita_sc.Arc58NfdInstanceMock_1a921e76
{


    //
    // Test-only NFD instance implementing the exact ABI and global-state surface
    //consumed by NFDPlugin.autoRenew.
    //
    public class Arc58NfdInstanceMockProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public Arc58NfdInstanceMockProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="name"> </param>
        /// <param name="owner"> </param>
        /// <param name="expiration"> </param>
        /// <param name="price"> </param>
        public async Task Create(string name, Algorand.Address owner, ulong expiration, ulong price, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 131, 190, 119, 13 };
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); ownerAbi.From(owner);
            var expirationAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); expirationAbi.From(expiration);
            var priceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); priceAbi.From(price);

            var result = await base.CallApp(new List<object> { abiHandle, nameAbi, ownerAbi, expirationAbi, priceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Create_Transactions(string name, Algorand.Address owner, ulong expiration, ulong price, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 131, 190, 119, 13 };
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); ownerAbi.From(owner);
            var expirationAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); expirationAbi.From(expiration);
            var priceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); priceAbi.From(price);

            return await base.MakeTransactionList(new List<object> { abiHandle, nameAbi, ownerAbi, expirationAbi, priceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="name"> </param>
        /// <param name="owner"> </param>
        /// <param name="expiration"> </param>
        /// <param name="price"> </param>
        public async Task Configure(string name, Algorand.Address owner, ulong expiration, ulong price, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 239, 96, 42, 43 };
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); ownerAbi.From(owner);
            var expirationAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); expirationAbi.From(expiration);
            var priceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); priceAbi.From(price);

            var result = await base.CallApp(new List<object> { abiHandle, nameAbi, ownerAbi, expirationAbi, priceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Configure_Transactions(string name, Algorand.Address owner, ulong expiration, ulong price, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 239, 96, 42, 43 };
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);
            var ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); ownerAbi.From(owner);
            var expirationAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); expirationAbi.From(expiration);
            var priceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); priceAbi.From(price);

            return await base.MakeTransactionList(new List<object> { abiHandle, nameAbi, ownerAbi, expirationAbi, priceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="name"> </param>
        public async Task SetName(string name, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 102, 247, 222, 215 };
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);

            var result = await base.CallApp(new List<object> { abiHandle, nameAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetName_Transactions(string name, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 102, 247, 222, 215 };
            var nameAbi = new AVM.ClientGenerator.ABI.ARC4.Types.String(); nameAbi.From(name);

            return await base.MakeTransactionList(new List<object> { abiHandle, nameAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="owner"> </param>
        public async Task SetOwner(Algorand.Address owner, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 100, 230, 24, 18 };
            var ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); ownerAbi.From(owner);

            var result = await base.CallApp(new List<object> { abiHandle, ownerAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetOwner_Transactions(Algorand.Address owner, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 100, 230, 24, 18 };
            var ownerAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); ownerAbi.From(owner);

            return await base.MakeTransactionList(new List<object> { abiHandle, ownerAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="expiration"> </param>
        public async Task SetExpiration(ulong expiration, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 77, 61, 171, 143 };
            var expirationAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); expirationAbi.From(expiration);

            var result = await base.CallApp(new List<object> { abiHandle, expirationAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetExpiration_Transactions(ulong expiration, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 77, 61, 171, 143 };
            var expirationAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); expirationAbi.From(expiration);

            return await base.MakeTransactionList(new List<object> { abiHandle, expirationAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///Makes this NFD a segment of `parentAppId`.
        ///</summary>
        /// <param name="parentAppId"> </param>
        public async Task SetParent(ulong parentAppId, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 36, 171, 205, 32 };
            var parentAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); parentAppIdAbi.From(parentAppId);

            var result = await base.CallApp(new List<object> { abiHandle, parentAppIdAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetParent_Transactions(ulong parentAppId, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 36, 171, 205, 32 };
            var parentAppIdAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); parentAppIdAbi.From(parentAppId);

            return await base.MakeTransactionList(new List<object> { abiHandle, parentAppIdAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="price"> </param>
        public async Task SetPrice(ulong price, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 168, 210, 5, 162 };
            var priceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); priceAbi.From(price);

            var result = await base.CallApp(new List<object> { abiHandle, priceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetPrice_Transactions(ulong price, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 168, 210, 5, 162 };
            var priceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); priceAbi.From(price);

            return await base.MakeTransactionList(new List<object> { abiHandle, priceAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="amount"> </param>
        public async Task SetSaleAmount(ulong amount, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 51, 107, 125, 181 };
            var amountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); amountAbi.From(amount);

            var result = await base.CallApp(new List<object> { abiHandle, amountAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetSaleAmount_Transactions(ulong amount, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 51, 107, 125, 181 };
            var amountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); amountAbi.From(amount);

            return await base.MakeTransactionList(new List<object> { abiHandle, amountAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="failPrice"> </param>
        /// <param name="failRenew"> </param>
        public async Task SetFailure(bool failPrice, bool failRenew, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 18, 161, 128, 3 };
            var failPriceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); failPriceAbi.From(failPrice);
            var failRenewAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); failRenewAbi.From(failRenew);

            var result = await base.CallApp(new List<object> { abiHandle, failPriceAbi, failRenewAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> SetFailure_Transactions(bool failPrice, bool failRenew, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 18, 161, 128, 3 };
            var failPriceAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); failPriceAbi.From(failPrice);
            var failRenewAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Bool(); failRenewAbi.From(failRenew);

            return await base.MakeTransactionList(new List<object> { abiHandle, failPriceAbi, failRenewAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        public async Task<ulong> GetRenewPrice(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 80, 244, 144, 194 };

            var result = await base.CallApp(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64();
            returnValueObj.Decode(lastLogReturnData);
            return BitConverter.ToUInt64(ReverseIfLittleEndian(lastLogReturnData), 0);

        }

        public async Task<List<Transaction>> GetRenewPrice_Transactions(Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 80, 244, 144, 194 };

            return await base.MakeTransactionList(new List<object> { abiHandle }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="payment"> </param>
        public async Task Renew(PaymentTransaction payment, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            _tx_transactions.AddRange(new List<Transaction> { payment });
            byte[] abiHandle = { 119, 253, 91, 116 };

            var result = await base.CallApp(new List<object> { abiHandle, payment }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Renew_Transactions(PaymentTransaction payment, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            _tx_transactions.AddRange(new List<Transaction> { payment });
            byte[] abiHandle = { 119, 253, 91, 116 };

            return await base.MakeTransactionList(new List<object> { abiHandle, payment }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="_sellAmount"> </param>
        /// <param name="_reservedFor"> </param>
        public async Task OfferForSale(ulong _sellAmount, Algorand.Address _reservedFor, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 80, 118, 217, 202 };
            var _sellAmountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); _sellAmountAbi.From(_sellAmount);
            var _reservedForAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); _reservedForAbi.From(_reservedFor);

            var result = await base.CallApp(new List<object> { abiHandle, _sellAmountAbi, _reservedForAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> OfferForSale_Transactions(ulong _sellAmount, Algorand.Address _reservedFor, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 80, 118, 217, 202 };
            var _sellAmountAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); _sellAmountAbi.From(_sellAmount);
            var _reservedForAbi = new AVM.ClientGenerator.ABI.ARC4.Types.Address(); _reservedForAbi.From(_reservedFor);

            return await base.MakeTransactionList(new List<object> { abiHandle, _sellAmountAbi, _reservedForAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="payment"> </param>
        public async Task Purchase(PaymentTransaction payment, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            _tx_transactions.AddRange(new List<Transaction> { payment });
            byte[] abiHandle = { 163, 146, 174, 130 };

            var result = await base.CallApp(new List<object> { abiHandle, payment }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Purchase_Transactions(PaymentTransaction payment, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            _tx_transactions.AddRange(new List<Transaction> { payment });
            byte[] abiHandle = { 163, 146, 174, 130 };

            return await base.MakeTransactionList(new List<object> { abiHandle, payment }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiQXJjNThOZmRJbnN0YW5jZU1vY2siLCJkZXNjIjoiVGVzdC1vbmx5IE5GRCBpbnN0YW5jZSBpbXBsZW1lbnRpbmcgdGhlIGV4YWN0IEFCSSBhbmQgZ2xvYmFsLXN0YXRlIHN1cmZhY2VcbmNvbnN1bWVkIGJ5IE5GRFBsdWdpbi5hdXRvUmVuZXcuIiwibmV0d29ya3MiOnt9LCJzdHJ1Y3RzIjp7fSwiTWV0aG9kcyI6W3sibmFtZSI6ImNyZWF0ZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJuYW1lIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoib3duZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImV4cGlyYXRpb24iLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InByaWNlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6WyJOb09wIl0sImNhbGwiOltdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6ImNvbmZpZ3VyZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJzdHJpbmciLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJuYW1lIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoib3duZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6ImV4cGlyYXRpb24iLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9LHsidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InByaWNlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6InNldE5hbWUiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoic3RyaW5nIiwic3RydWN0IjpudWxsLCJuYW1lIjoibmFtZSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJzZXRPd25lciIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJhZGRyZXNzIiwic3RydWN0IjpudWxsLCJuYW1lIjoib3duZXIiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic2V0RXhwaXJhdGlvbiIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJleHBpcmF0aW9uIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6InNldFBhcmVudCIsImRlc2MiOiJNYWtlcyB0aGlzIE5GRCBhIHNlZ21lbnQgb2YgYHBhcmVudEFwcElkYC4iLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoicGFyZW50QXBwSWQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic2V0UHJpY2UiLCJkZXNjIjpudWxsLCJhcmdzIjpbeyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJuYW1lIjoicHJpY2UiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic2V0U2FsZUFtb3VudCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJhbW91bnQiLCJkZXNjIjpudWxsLCJkZWZhdWx0VmFsdWUiOm51bGx9XSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic2V0RmFpbHVyZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJib29sIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmFpbFByaWNlIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJib29sIiwic3RydWN0IjpudWxsLCJuYW1lIjoiZmFpbFJlbmV3IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6ImdldFJlbmV3UHJpY2UiLCJkZXNjIjpudWxsLCJhcmdzIjpbXSwicmV0dXJucyI6eyJ0eXBlIjoidWludDY0Iiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJyZW5ldyIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJwYXkiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJwYXltZW50IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19LHsibmFtZSI6Im9mZmVyRm9yU2FsZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJfc2VsbEFtb3VudCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYWRkcmVzcyIsInN0cnVjdCI6bnVsbCwibmFtZSI6Il9yZXNlcnZlZEZvciIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJwdXJjaGFzZSIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJwYXkiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJwYXltZW50IiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6InZvaWQiLCJzdHJ1Y3QiOm51bGwsImRlc2MiOm51bGx9LCJhY3Rpb25zIjp7ImNyZWF0ZSI6W10sImNhbGwiOlsiTm9PcCJdfSwicmVhZG9ubHkiOmZhbHNlLCJldmVudHMiOltdLCJyZWNvbW1lbmRhdGlvbnMiOnsiaW5uZXJUcmFuc2FjdGlvbkNvdW50IjpudWxsLCJib3hlcyI6bnVsbCwiYWNjb3VudHMiOm51bGwsImFwcHMiOm51bGwsImFzc2V0cyI6bnVsbH19XSwic3RhdGUiOnsic2NoZW1hIjp7Imdsb2JhbCI6eyJpbnRzIjo3LCJieXRlcyI6NX0sImxvY2FsIjp7ImludHMiOjAsImJ5dGVzIjowfX0sImtleXMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9fSwibWFwcyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH19fSwiYmFyZUFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6W119LCJzb3VyY2VJbmZvIjp7ImFwcHJvdmFsIjp7InNvdXJjZUluZm8iOlt7InBjIjpbNTY5LDU3NSw2MDIsNjI0LDYzNiw2NjEsNzAyLDcxM10sImVycm9yTWVzc2FnZSI6ImNoZWNrIEdsb2JhbFN0YXRlIGV4aXN0cyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzI2MiwzNDcsNDI4XSwiZXJyb3JNZXNzYWdlIjoiaW52YWxpZCBhcnJheSBsZW5ndGggaGVhZGVyIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbNTQxLDU1MV0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBhcmM0LmJvb2wiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyNzAsMzU1LDQzNl0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBhcmM0LmR5bmFtaWNfYXJyYXk8YXJjNC51aW50OD4iLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyODEsMzY2LDQ1Myw2NTddLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC5zdGF0aWNfYXJyYXk8YXJjNC51aW50OCwgMzI+IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMjg5LDI5OCwzNzQsMzgzLDQ2Niw0ODIsNTExLDUyNSw2NTBdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC51aW50NjQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls1OTcsNjc4XSwiZXJyb3JNZXNzYWdlIjoidHJhbnNhY3Rpb24gdHlwZSBpcyBwYXkiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9XSwicGNPZmZzZXRNZXRob2QiOiJub25lIn0sImNsZWFyIjp7InNvdXJjZUluZm8iOltdLCJwY09mZnNldE1ldGhvZCI6Im5vbmUifX0sInNvdXJjZSI6eyJhcHByb3ZhbCI6IkkzQnlZV2R0WVNCMlpYSnphVzl1SURFeENpTndjbUZuYldFZ2RIbHdaWFJ5WVdOcklHWmhiSE5sQ2dvdkx5QkFZV3huYjNKaGJtUm1iM1Z1WkdGMGFXOXVMMkZzWjI5eVlXNWtMWFI1Y0dWelkzSnBjSFF2WVhKak5DOXBibVJsZUM1a0xuUnpPanBEYjI1MGNtRmpkQzVoY0hCeWIzWmhiRkJ5YjJkeVlXMG9LU0F0UGlCMWFXNTBOalE2Q20xaGFXNDZDaUFnSUNCcGJuUmpZbXh2WTJzZ01DQXhJRGdnTXpJS0lDQWdJR0o1ZEdWallteHZZMnNnSW5SbGMzUmZjSEpwWTJVaUlDSnBMbTkzYm1WeUxtRWlJQ0p5Wlc1bGQxOWpiM1Z1ZENJZ0ltOTNibVZ5YzJocGNGOWpZV3hzY3lJZ0ltWmhhV3hmY0hKcFkyVWlJQ0ptWVdsc1gzSmxibVYzSWlBaWFTNXVZVzFsSWlBaWFTNWxlSEJwY21GMGFXOXVWR2x0WlNJZ0lteGhjM1JmY0dGNWJXVnVkQ0lnSW5CMWNtTm9ZWE5sWDJOdmRXNTBJaUFpYVM1elpXeHNZVzEwSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qa3hDaUFnSUNBdkx5QmxlSEJ2Y25RZ1kyeGhjM01nUVhKak5UaE9abVJKYm5OMFlXNWpaVTF2WTJzZ1pYaDBaVzVrY3lCRGIyNTBjbUZqZENCN0NpQWdJQ0IwZUc0Z1QyNURiMjF3YkdWMGFXOXVDaUFnSUNBaENpQWdJQ0JoYzNObGNuUUtJQ0FnSUhSNGJpQkJjSEJzYVdOaGRHbHZia2xFQ2lBZ0lDQmllaUJ0WVdsdVgyTnlaV0YwWlY5T2IwOXdRREUyQ2lBZ0lDQndkWE5vWW5sMFpYTnpJREI0WldZMk1ESmhNbUlnTUhnMk5tWTNaR1ZrTnlBd2VEWTBaVFl4T0RFeUlEQjROR1F6WkdGaU9HWWdNSGd5TkdGaVkyUXlNQ0F3ZUdFNFpESXdOV0V5SURCNE16TTJZamRrWWpVZ01IZ3hNbUV4T0RBd015QXdlRFV3WmpRNU1HTXlJREI0TnpkbVpEVmlOelFnTUhnMU1EYzJaRGxqWVNBd2VHRXpPVEpoWlRneUlDOHZJRzFsZEdodlpDQWlZMjl1Wm1sbmRYSmxLSE4wY21sdVp5eGhaR1J5WlhOekxIVnBiblEyTkN4MWFXNTBOalFwZG05cFpDSXNJRzFsZEdodlpDQWljMlYwVG1GdFpTaHpkSEpwYm1jcGRtOXBaQ0lzSUcxbGRHaHZaQ0FpYzJWMFQzZHVaWElvWVdSa2NtVnpjeWwyYjJsa0lpd2diV1YwYUc5a0lDSnpaWFJGZUhCcGNtRjBhVzl1S0hWcGJuUTJOQ2wyYjJsa0lpd2diV1YwYUc5a0lDSnpaWFJRWVhKbGJuUW9kV2x1ZERZMEtYWnZhV1FpTENCdFpYUm9iMlFnSW5ObGRGQnlhV05sS0hWcGJuUTJOQ2wyYjJsa0lpd2diV1YwYUc5a0lDSnpaWFJUWVd4bFFXMXZkVzUwS0hWcGJuUTJOQ2wyYjJsa0lpd2diV1YwYUc5a0lDSnpaWFJHWVdsc2RYSmxLR0p2YjJ3c1ltOXZiQ2wyYjJsa0lpd2diV1YwYUc5a0lDSm5aWFJTWlc1bGQxQnlhV05sS0NsMWFXNTBOalFpTENCdFpYUm9iMlFnSW5KbGJtVjNLSEJoZVNsMmIybGtJaXdnYldWMGFHOWtJQ0p2Wm1abGNrWnZjbE5oYkdVb2RXbHVkRFkwTEdGa1pISmxjM01wZG05cFpDSXNJRzFsZEdodlpDQWljSFZ5WTJoaGMyVW9jR0Y1S1hadmFXUWlDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXdDaUFnSUNCdFlYUmphQ0JqYjI1bWFXZDFjbVVnYzJWMFRtRnRaU0J6WlhSUGQyNWxjaUJ6WlhSRmVIQnBjbUYwYVc5dUlITmxkRkJoY21WdWRDQnpaWFJRY21salpTQnpaWFJUWVd4bFFXMXZkVzUwSUhObGRFWmhhV3gxY21VZ1oyVjBVbVZ1WlhkUWNtbGpaU0J5Wlc1bGR5QnZabVpsY2tadmNsTmhiR1VnY0hWeVkyaGhjMlVLSUNBZ0lHVnljZ29LYldGcGJsOWpjbVZoZEdWZlRtOVBjRUF4TmpvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzVNUW9nSUNBZ0x5OGdaWGh3YjNKMElHTnNZWE56SUVGeVl6VTRUbVprU1c1emRHRnVZMlZOYjJOcklHVjRkR1Z1WkhNZ1EyOXVkSEpoWTNRZ2V3b2dJQ0FnY0hWemFHSjVkR1Z6SURCNE9ETmlaVGMzTUdRZ0x5OGdiV1YwYUc5a0lDSmpjbVZoZEdVb2MzUnlhVzVuTEdGa1pISmxjM01zZFdsdWREWTBMSFZwYm5RMk5DbDJiMmxrSWdvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTUFvZ0lDQWdiV0YwWTJnZ1kzSmxZWFJsQ2lBZ0lDQmxjbklLQ2dvdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02T2tGeVl6VTRUbVprU1c1emRHRnVZMlZOYjJOckxtTnlaV0YwWlZ0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNtTnlaV0YwWlRvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hNRFVLSUNBZ0lDOHZJRUJoWW1sdFpYUm9iMlFvZXlCdmJrTnlaV0YwWlRvZ0ozSmxjWFZwY21VbklIMHBDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JsZUhSeVlXTjBYM1ZwYm5ReE5pQXZMeUJ2YmlCbGNuSnZjam9nYVc1MllXeHBaQ0JoY25KaGVTQnNaVzVuZEdnZ2FHVmhaR1Z5Q2lBZ0lDQndkWE5vYVc1MElESUtJQ0FnSUNzS0lDQWdJR1JwWnlBeENpQWdJQ0JzWlc0S0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdVpIbHVZVzFwWTE5aGNuSmhlVHhoY21NMExuVnBiblE0UGdvZ0lDQWdaWGgwY21GamRDQXlJREFLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJRElLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCcGJuUmpYek1nTHk4Z016SUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVjM1JoZEdsalgyRnljbUY1UEdGeVl6UXVkV2x1ZERnc0lETXlQZ29nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNd29nSUNBZ1pIVndDaUFnSUNCc1pXNEtJQ0FnSUdsdWRHTmZNaUF2THlBNENpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1ZG1Gc2FXUWdiblZ0WW1WeUlHOW1JR0o1ZEdWeklHWnZjaUJoY21NMExuVnBiblEyTkFvZ0lDQWdZblJ2YVFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTkFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTWlBdkx5QTRDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMblZwYm5RMk5Bb2dJQ0FnWW5SdmFRb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPamt5Q2lBZ0lDQXZMeUJ1WVcxbElEMGdSMnh2WW1Gc1UzUmhkR1U4YzNSeWFXNW5QaWg3SUd0bGVUb2dUa1pFUjJ4dlltRnNVM1JoZEdWTFpYbHpUbUZ0WlNCOUtRb2dJQ0FnWW5sMFpXTWdOaUF2THlBaWFTNXVZVzFsSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXdOd29nSUNBZ0x5OGdkR2hwY3k1dVlXMWxMblpoYkhWbElEMGdibUZ0WlFvZ0lDQWdkVzVqYjNabGNpQTBDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2prekNpQWdJQ0F2THlCdmQyNWxjaUE5SUVkc2IySmhiRk4wWVhSbFBFRmpZMjkxYm5RK0tIc2dhMlY1T2lCT1JrUkhiRzlpWVd4VGRHRjBaVXRsZVU5M2JtVnlJSDBwQ2lBZ0lDQmllWFJsWTE4eElDOHZJQ0pwTG05M2JtVnlMbUVpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UQTRDaUFnSUNBdkx5QjBhR2x6TG05M2JtVnlMblpoYkhWbElEMGdiM2R1WlhJS0lDQWdJSFZ1WTI5MlpYSWdNd29nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE1Ea0tJQ0FnSUM4dklIUm9hWE11Wlhod2FYSmhkR2x2Ymk1MllXeDFaU0E5SUdsMGIySW9aWGh3YVhKaGRHbHZiaWtLSUNBZ0lITjNZWEFLSUNBZ0lHbDBiMklLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNU5Bb2dJQ0FnTHk4Z1pYaHdhWEpoZEdsdmJpQTlJRWRzYjJKaGJGTjBZWFJsUEdKNWRHVnpQaWg3SUd0bGVUb2dUa1pFUjJ4dlltRnNVM1JoZEdWTFpYbEZlSEJwY21GMGFXOXVWR2x0WlNCOUtRb2dJQ0FnWW5sMFpXTWdOeUF2THlBaWFTNWxlSEJwY21GMGFXOXVWR2x0WlNJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hNRGtLSUNBZ0lDOHZJSFJvYVhNdVpYaHdhWEpoZEdsdmJpNTJZV3gxWlNBOUlHbDBiMklvWlhod2FYSmhkR2x2YmlrS0lDQWdJSE4zWVhBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPVFVLSUNBZ0lDOHZJSEJ5YVdObElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKM1JsYzNSZmNISnBZMlVuSUgwcENpQWdJQ0JpZVhSbFkxOHdJQzh2SUNKMFpYTjBYM0J5YVdObElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakV4TUFvZ0lDQWdMeThnZEdocGN5NXdjbWxqWlM1MllXeDFaU0E5SUhCeWFXTmxDaUFnSUNCemQyRndDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2prM0NpQWdJQ0F2THlCeVpXNWxkME52ZFc1MElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKM0psYm1WM1gyTnZkVzUwSnlCOUtRb2dJQ0FnWW5sMFpXTmZNaUF2THlBaWNtVnVaWGRmWTI5MWJuUWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRFeENpQWdJQ0F2THlCMGFHbHpMbkpsYm1WM1EyOTFiblF1ZG1Gc2RXVWdQU0F3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNU9Bb2dJQ0FnTHk4Z2JHRnpkRkJoZVcxbGJuUWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuYkdGemRGOXdZWGx0Wlc1MEp5QjlLUW9nSUNBZ1lubDBaV01nT0NBdkx5QWliR0Z6ZEY5d1lYbHRaVzUwSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXhNZ29nSUNBZ0x5OGdkR2hwY3k1c1lYTjBVR0Y1YldWdWRDNTJZV3gxWlNBOUlEQUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPams1Q2lBZ0lDQXZMeUJ2ZDI1bGNuTm9hWEJEWVd4c2N5QTlJRWRzYjJKaGJGTjBZWFJsUEhWcGJuUTJORDRvZXlCclpYazZJQ2R2ZDI1bGNuTm9hWEJmWTJGc2JITW5JSDBwQ2lBZ0lDQmllWFJsWTE4eklDOHZJQ0p2ZDI1bGNuTm9hWEJmWTJGc2JITWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRFekNpQWdJQ0F2THlCMGFHbHpMbTkzYm1WeWMyaHBjRU5oYkd4ekxuWmhiSFZsSUQwZ01Bb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNVEF3Q2lBZ0lDQXZMeUJtWVdsc1VISnBZMlVnUFNCSGJHOWlZV3hUZEdGMFpUeGliMjlzWldGdVBpaDdJR3RsZVRvZ0oyWmhhV3hmY0hKcFkyVW5JSDBwQ2lBZ0lDQmllWFJsWXlBMElDOHZJQ0ptWVdsc1gzQnlhV05sSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXhOQW9nSUNBZ0x5OGdkR2hwY3k1bVlXbHNVSEpwWTJVdWRtRnNkV1VnUFNCbVlXeHpaUW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRBeENpQWdJQ0F2THlCbVlXbHNVbVZ1WlhjZ1BTQkhiRzlpWVd4VGRHRjBaVHhpYjI5c1pXRnVQaWg3SUd0bGVUb2dKMlpoYVd4ZmNtVnVaWGNuSUgwcENpQWdJQ0JpZVhSbFl5QTFJQzh2SUNKbVlXbHNYM0psYm1WM0lnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakV4TlFvZ0lDQWdMeThnZEdocGN5NW1ZV2xzVW1WdVpYY3VkbUZzZFdVZ1BTQm1ZV3h6WlFvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UQXpDaUFnSUNBdkx5QndkWEpqYUdGelpVTnZkVzUwSUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0ozQjFjbU5vWVhObFgyTnZkVzUwSnlCOUtRb2dJQ0FnWW5sMFpXTWdPU0F2THlBaWNIVnlZMmhoYzJWZlkyOTFiblFpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1URTJDaUFnSUNBdkx5QjBhR2x6TG5CMWNtTm9ZWE5sUTI5MWJuUXVkbUZzZFdVZ1BTQXdDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TURVS0lDQWdJQzh2SUVCaFltbHRaWFJvYjJRb2V5QnZia055WldGMFpUb2dKM0psY1hWcGNtVW5JSDBwQ2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pwQmNtTTFPRTVtWkVsdWMzUmhibU5sVFc5amF5NWpiMjVtYVdkMWNtVmJjbTkxZEdsdVoxMG9LU0F0UGlCMmIybGtPZ3BqYjI1bWFXZDFjbVU2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1URTVDaUFnSUNBdkx5QmpiMjVtYVdkMWNtVW9ibUZ0WlRvZ2MzUnlhVzVuTENCdmQyNWxjam9nUVdOamIzVnVkQ3dnWlhod2FYSmhkR2x2YmpvZ2RXbHVkRFkwTENCd2NtbGpaVG9nZFdsdWREWTBLVG9nZG05cFpDQjdDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JsZUhSeVlXTjBYM1ZwYm5ReE5pQXZMeUJ2YmlCbGNuSnZjam9nYVc1MllXeHBaQ0JoY25KaGVTQnNaVzVuZEdnZ2FHVmhaR1Z5Q2lBZ0lDQndkWE5vYVc1MElESUtJQ0FnSUNzS0lDQWdJR1JwWnlBeENpQWdJQ0JzWlc0S0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdhVzUyWVd4cFpDQnVkVzFpWlhJZ2IyWWdZbmwwWlhNZ1ptOXlJR0Z5WXpRdVpIbHVZVzFwWTE5aGNuSmhlVHhoY21NMExuVnBiblE0UGdvZ0lDQWdaWGgwY21GamRDQXlJREFLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJRElLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCcGJuUmpYek1nTHk4Z016SUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVjM1JoZEdsalgyRnljbUY1UEdGeVl6UXVkV2x1ZERnc0lETXlQZ29nSUNBZ2RIaHVZU0JCY0hCc2FXTmhkR2x2YmtGeVozTWdNd29nSUNBZ1pIVndDaUFnSUNCc1pXNEtJQ0FnSUdsdWRHTmZNaUF2THlBNENpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1ZG1Gc2FXUWdiblZ0WW1WeUlHOW1JR0o1ZEdWeklHWnZjaUJoY21NMExuVnBiblEyTkFvZ0lDQWdZblJ2YVFvZ0lDQWdkSGh1WVNCQmNIQnNhV05oZEdsdmJrRnlaM01nTkFvZ0lDQWdaSFZ3Q2lBZ0lDQnNaVzRLSUNBZ0lHbHVkR05mTWlBdkx5QTRDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBJQzh2SUdsdWRtRnNhV1FnYm5WdFltVnlJRzltSUdKNWRHVnpJR1p2Y2lCaGNtTTBMblZwYm5RMk5Bb2dJQ0FnWW5SdmFRb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPamt5Q2lBZ0lDQXZMeUJ1WVcxbElEMGdSMnh2WW1Gc1UzUmhkR1U4YzNSeWFXNW5QaWg3SUd0bGVUb2dUa1pFUjJ4dlltRnNVM1JoZEdWTFpYbHpUbUZ0WlNCOUtRb2dJQ0FnWW5sMFpXTWdOaUF2THlBaWFTNXVZVzFsSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXlNQW9nSUNBZ0x5OGdkR2hwY3k1dVlXMWxMblpoYkhWbElEMGdibUZ0WlFvZ0lDQWdkVzVqYjNabGNpQTBDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2prekNpQWdJQ0F2THlCdmQyNWxjaUE5SUVkc2IySmhiRk4wWVhSbFBFRmpZMjkxYm5RK0tIc2dhMlY1T2lCT1JrUkhiRzlpWVd4VGRHRjBaVXRsZVU5M2JtVnlJSDBwQ2lBZ0lDQmllWFJsWTE4eElDOHZJQ0pwTG05M2JtVnlMbUVpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1USXhDaUFnSUNBdkx5QjBhR2x6TG05M2JtVnlMblpoYkhWbElEMGdiM2R1WlhJS0lDQWdJSFZ1WTI5MlpYSWdNd29nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE1qSUtJQ0FnSUM4dklIUm9hWE11Wlhod2FYSmhkR2x2Ymk1MllXeDFaU0E5SUdsMGIySW9aWGh3YVhKaGRHbHZiaWtLSUNBZ0lITjNZWEFLSUNBZ0lHbDBiMklLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNU5Bb2dJQ0FnTHk4Z1pYaHdhWEpoZEdsdmJpQTlJRWRzYjJKaGJGTjBZWFJsUEdKNWRHVnpQaWg3SUd0bGVUb2dUa1pFUjJ4dlltRnNVM1JoZEdWTFpYbEZlSEJwY21GMGFXOXVWR2x0WlNCOUtRb2dJQ0FnWW5sMFpXTWdOeUF2THlBaWFTNWxlSEJwY21GMGFXOXVWR2x0WlNJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hNaklLSUNBZ0lDOHZJSFJvYVhNdVpYaHdhWEpoZEdsdmJpNTJZV3gxWlNBOUlHbDBiMklvWlhod2FYSmhkR2x2YmlrS0lDQWdJSE4zWVhBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPVFVLSUNBZ0lDOHZJSEJ5YVdObElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKM1JsYzNSZmNISnBZMlVuSUgwcENpQWdJQ0JpZVhSbFkxOHdJQzh2SUNKMFpYTjBYM0J5YVdObElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakV5TXdvZ0lDQWdMeThnZEdocGN5NXdjbWxqWlM1MllXeDFaU0E5SUhCeWFXTmxDaUFnSUNCemQyRndDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2prM0NpQWdJQ0F2THlCeVpXNWxkME52ZFc1MElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKM0psYm1WM1gyTnZkVzUwSnlCOUtRb2dJQ0FnWW5sMFpXTmZNaUF2THlBaWNtVnVaWGRmWTI5MWJuUWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRJMENpQWdJQ0F2THlCMGFHbHpMbkpsYm1WM1EyOTFiblF1ZG1Gc2RXVWdQU0F3Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ1lYQndYMmRzYjJKaGJGOXdkWFFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNU9Bb2dJQ0FnTHk4Z2JHRnpkRkJoZVcxbGJuUWdQU0JIYkc5aVlXeFRkR0YwWlR4MWFXNTBOalErS0hzZ2EyVjVPaUFuYkdGemRGOXdZWGx0Wlc1MEp5QjlLUW9nSUNBZ1lubDBaV01nT0NBdkx5QWliR0Z6ZEY5d1lYbHRaVzUwSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXlOUW9nSUNBZ0x5OGdkR2hwY3k1c1lYTjBVR0Y1YldWdWRDNTJZV3gxWlNBOUlEQUtJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPams1Q2lBZ0lDQXZMeUJ2ZDI1bGNuTm9hWEJEWVd4c2N5QTlJRWRzYjJKaGJGTjBZWFJsUEhWcGJuUTJORDRvZXlCclpYazZJQ2R2ZDI1bGNuTm9hWEJmWTJGc2JITW5JSDBwQ2lBZ0lDQmllWFJsWTE4eklDOHZJQ0p2ZDI1bGNuTm9hWEJmWTJGc2JITWlDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRJMkNpQWdJQ0F2THlCMGFHbHpMbTkzYm1WeWMyaHBjRU5oYkd4ekxuWmhiSFZsSUQwZ01Bb2dJQ0FnYVc1MFkxOHdJQzh2SURBS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmY0hWMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNVEF3Q2lBZ0lDQXZMeUJtWVdsc1VISnBZMlVnUFNCSGJHOWlZV3hUZEdGMFpUeGliMjlzWldGdVBpaDdJR3RsZVRvZ0oyWmhhV3hmY0hKcFkyVW5JSDBwQ2lBZ0lDQmllWFJsWXlBMElDOHZJQ0ptWVdsc1gzQnlhV05sSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXlOd29nSUNBZ0x5OGdkR2hwY3k1bVlXbHNVSEpwWTJVdWRtRnNkV1VnUFNCbVlXeHpaUW9nSUNBZ2FXNTBZMTh3SUM4dklEQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRBeENpQWdJQ0F2THlCbVlXbHNVbVZ1WlhjZ1BTQkhiRzlpWVd4VGRHRjBaVHhpYjI5c1pXRnVQaWg3SUd0bGVUb2dKMlpoYVd4ZmNtVnVaWGNuSUgwcENpQWdJQ0JpZVhSbFl5QTFJQzh2SUNKbVlXbHNYM0psYm1WM0lnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakV5T0FvZ0lDQWdMeThnZEdocGN5NW1ZV2xzVW1WdVpYY3VkbUZzZFdVZ1BTQm1ZV3h6WlFvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1URTVDaUFnSUNBdkx5QmpiMjVtYVdkMWNtVW9ibUZ0WlRvZ2MzUnlhVzVuTENCdmQyNWxjam9nUVdOamIzVnVkQ3dnWlhod2FYSmhkR2x2YmpvZ2RXbHVkRFkwTENCd2NtbGpaVG9nZFdsdWREWTBLVG9nZG05cFpDQjdDaUFnSUNCcGJuUmpYekVnTHk4Z01Rb2dJQ0FnY21WMGRYSnVDZ29LTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPanBCY21NMU9FNW1aRWx1YzNSaGJtTmxUVzlqYXk1elpYUk9ZVzFsVzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS2MyVjBUbUZ0WlRvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hNekVLSUNBZ0lDOHZJSE5sZEU1aGJXVW9ibUZ0WlRvZ2MzUnlhVzVuS1RvZ2RtOXBaQ0I3Q2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF4Q2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNCbGVIUnlZV04wWDNWcGJuUXhOaUF2THlCdmJpQmxjbkp2Y2pvZ2FXNTJZV3hwWkNCaGNuSmhlU0JzWlc1bmRHZ2dhR1ZoWkdWeUNpQWdJQ0J3ZFhOb2FXNTBJRElLSUNBZ0lDc0tJQ0FnSUdScFp5QXhDaUFnSUNCc1pXNEtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVaSGx1WVcxcFkxOWhjbkpoZVR4aGNtTTBMblZwYm5RNFBnb2dJQ0FnWlhoMGNtRmpkQ0F5SURBS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzVNZ29nSUNBZ0x5OGdibUZ0WlNBOUlFZHNiMkpoYkZOMFlYUmxQSE4wY21sdVp6NG9leUJyWlhrNklFNUdSRWRzYjJKaGJGTjBZWFJsUzJWNWMwNWhiV1VnZlNrS0lDQWdJR0o1ZEdWaklEWWdMeThnSW1rdWJtRnRaU0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE16SUtJQ0FnSUM4dklIUm9hWE11Ym1GdFpTNTJZV3gxWlNBOUlHNWhiV1VLSUNBZ0lITjNZWEFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UTXhDaUFnSUNBdkx5QnpaWFJPWVcxbEtHNWhiV1U2SUhOMGNtbHVaeWs2SUhadmFXUWdld29nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUhKbGRIVnliZ29LQ2k4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem82UVhKak5UaE9abVJKYm5OMFlXNWpaVTF2WTJzdWMyVjBUM2R1WlhKYmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncHpaWFJQZDI1bGNqb0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TXpVS0lDQWdJQzh2SUhObGRFOTNibVZ5S0c5M2JtVnlPaUJCWTJOdmRXNTBLVG9nZG05cFpDQjdDaUFnSUNCMGVHNWhJRUZ3Y0d4cFkyRjBhVzl1UVhKbmN5QXhDaUFnSUNCa2RYQUtJQ0FnSUd4bGJnb2dJQ0FnYVc1MFkxOHpJQzh2SURNeUNpQWdJQ0E5UFFvZ0lDQWdZWE56WlhKMElDOHZJR2x1ZG1Gc2FXUWdiblZ0WW1WeUlHOW1JR0o1ZEdWeklHWnZjaUJoY21NMExuTjBZWFJwWTE5aGNuSmhlVHhoY21NMExuVnBiblE0TENBek1qNEtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem81TXdvZ0lDQWdMeThnYjNkdVpYSWdQU0JIYkc5aVlXeFRkR0YwWlR4QlkyTnZkVzUwUGloN0lHdGxlVG9nVGtaRVIyeHZZbUZzVTNSaGRHVkxaWGxQZDI1bGNpQjlLUW9nSUNBZ1lubDBaV05mTVNBdkx5QWlhUzV2ZDI1bGNpNWhJZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFek5nb2dJQ0FnTHk4Z2RHaHBjeTV2ZDI1bGNpNTJZV3gxWlNBOUlHOTNibVZ5Q2lBZ0lDQnpkMkZ3Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXpOUW9nSUNBZ0x5OGdjMlYwVDNkdVpYSW9iM2R1WlhJNklFRmpZMjkxYm5RcE9pQjJiMmxrSUhzS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQnlaWFIxY200S0Nnb3ZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk9rRnlZelU0VG1aa1NXNXpkR0Z1WTJWTmIyTnJMbk5sZEVWNGNHbHlZWFJwYjI1YmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncHpaWFJGZUhCcGNtRjBhVzl1T2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXpPUW9nSUNBZ0x5OGdjMlYwUlhod2FYSmhkR2x2YmlobGVIQnBjbUYwYVc5dU9pQjFhVzUwTmpRcE9pQjJiMmxrSUhzS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURFS0lDQWdJR1IxY0FvZ0lDQWdiR1Z1Q2lBZ0lDQnBiblJqWHpJZ0x5OGdPQW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzUxYVc1ME5qUUtJQ0FnSUdKMGIya0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TkRBS0lDQWdJQzh2SUhSb2FYTXVaWGh3YVhKaGRHbHZiaTUyWVd4MVpTQTlJR2wwYjJJb1pYaHdhWEpoZEdsdmJpa0tJQ0FnSUdsMGIySUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem81TkFvZ0lDQWdMeThnWlhod2FYSmhkR2x2YmlBOUlFZHNiMkpoYkZOMFlYUmxQR0o1ZEdWelBpaDdJR3RsZVRvZ1RrWkVSMnh2WW1Gc1UzUmhkR1ZMWlhsRmVIQnBjbUYwYVc5dVZHbHRaU0I5S1FvZ0lDQWdZbmwwWldNZ055QXZMeUFpYVM1bGVIQnBjbUYwYVc5dVZHbHRaU0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE5EQUtJQ0FnSUM4dklIUm9hWE11Wlhod2FYSmhkR2x2Ymk1MllXeDFaU0E5SUdsMGIySW9aWGh3YVhKaGRHbHZiaWtLSUNBZ0lITjNZWEFLSUNBZ0lHRndjRjluYkc5aVlXeGZjSFYwQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UTTVDaUFnSUNBdkx5QnpaWFJGZUhCcGNtRjBhVzl1S0dWNGNHbHlZWFJwYjI0NklIVnBiblEyTkNrNklIWnZhV1FnZXdvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lISmxkSFZ5YmdvS0NpOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNlFYSmpOVGhPWm1SSmJuTjBZVzVqWlUxdlkyc3VjMlYwVUdGeVpXNTBXM0p2ZFhScGJtZGRLQ2tnTFQ0Z2RtOXBaRG9LYzJWMFVHRnlaVzUwT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRTBOQW9nSUNBZ0x5OGdjMlYwVUdGeVpXNTBLSEJoY21WdWRFRndjRWxrT2lCMWFXNTBOalFwT2lCMmIybGtJSHNLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREVLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCcGJuUmpYeklnTHk4Z09Bb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNTFhVzUwTmpRS0lDQWdJR0owYjJrS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hORFVLSUNBZ0lDOHZJSFJvYVhNdWNHRnlaVzUwUVhCd1NXUXVkbUZzZFdVZ1BTQnBkRzlpS0hCaGNtVnVkRUZ3Y0Vsa0tRb2dJQ0FnYVhSdllnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPamsyQ2lBZ0lDQXZMeUJ3WVhKbGJuUkJjSEJKWkNBOUlFZHNiMkpoYkZOMFlYUmxQR0o1ZEdWelBpaDdJR3RsZVRvZ1RrWkVSMnh2WW1Gc1UzUmhkR1ZMWlhsUVlYSmxiblJCY0hCSlpDQjlLUW9nSUNBZ2NIVnphR0o1ZEdWeklDSnBMbkJoY21WdWRFRndjRWxFSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRTBOUW9nSUNBZ0x5OGdkR2hwY3k1d1lYSmxiblJCY0hCSlpDNTJZV3gxWlNBOUlHbDBiMklvY0dGeVpXNTBRWEJ3U1dRcENpQWdJQ0J6ZDJGd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUwTkFvZ0lDQWdMeThnYzJWMFVHRnlaVzUwS0hCaGNtVnVkRUZ3Y0Vsa09pQjFhVzUwTmpRcE9pQjJiMmxrSUhzS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQnlaWFIxY200S0Nnb3ZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk9rRnlZelU0VG1aa1NXNXpkR0Z1WTJWTmIyTnJMbk5sZEZCeWFXTmxXM0p2ZFhScGJtZGRLQ2tnTFQ0Z2RtOXBaRG9LYzJWMFVISnBZMlU2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UUTRDaUFnSUNBdkx5QnpaWFJRY21salpTaHdjbWxqWlRvZ2RXbHVkRFkwS1RvZ2RtOXBaQ0I3Q2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF4Q2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2FXNTBZMTh5SUM4dklEZ0tJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVkV2x1ZERZMENpQWdJQ0JpZEc5cENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPVFVLSUNBZ0lDOHZJSEJ5YVdObElEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKM1JsYzNSZmNISnBZMlVuSUgwcENpQWdJQ0JpZVhSbFkxOHdJQzh2SUNKMFpYTjBYM0J5YVdObElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUwT1FvZ0lDQWdMeThnZEdocGN5NXdjbWxqWlM1MllXeDFaU0E5SUhCeWFXTmxDaUFnSUNCemQyRndDaUFnSUNCaGNIQmZaMnh2WW1Gc1gzQjFkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFME9Bb2dJQ0FnTHk4Z2MyVjBVSEpwWTJVb2NISnBZMlU2SUhWcGJuUTJOQ2s2SUhadmFXUWdld29nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUhKbGRIVnliZ29LQ2k4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem82UVhKak5UaE9abVJKYm5OMFlXNWpaVTF2WTJzdWMyVjBVMkZzWlVGdGIzVnVkRnR5YjNWMGFXNW5YU2dwSUMwK0lIWnZhV1E2Q25ObGRGTmhiR1ZCYlc5MWJuUTZDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRVeUNpQWdJQ0F2THlCelpYUlRZV3hsUVcxdmRXNTBLR0Z0YjNWdWREb2dkV2x1ZERZMEtUb2dkbTlwWkNCN0NpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeENpQWdJQ0JrZFhBS0lDQWdJR3hsYmdvZ0lDQWdhVzUwWTE4eUlDOHZJRGdLSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFnTHk4Z2FXNTJZV3hwWkNCdWRXMWlaWElnYjJZZ1lubDBaWE1nWm05eUlHRnlZelF1ZFdsdWREWTBDaUFnSUNCaWRHOXBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRVekNpQWdJQ0F2THlCMGFHbHpMbk5oYkdWQmJXOTFiblF1ZG1Gc2RXVWdQU0JwZEc5aUtHRnRiM1Z1ZENrS0lDQWdJR2wwYjJJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hNRElLSUNBZ0lDOHZJSE5oYkdWQmJXOTFiblFnUFNCSGJHOWlZV3hUZEdGMFpUeGllWFJsY3o0b2V5QnJaWGs2SUU1R1JFZHNiMkpoYkZOMFlYUmxTMlY1VTJGc1pVRnRiM1Z1ZEV0bGVTQjlLUW9nSUNBZ1lubDBaV01nTVRBZ0x5OGdJbWt1YzJWc2JHRnRkQ0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE5UTUtJQ0FnSUM4dklIUm9hWE11YzJGc1pVRnRiM1Z1ZEM1MllXeDFaU0E5SUdsMGIySW9ZVzF2ZFc1MEtRb2dJQ0FnYzNkaGNBb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TlRJS0lDQWdJQzh2SUhObGRGTmhiR1ZCYlc5MWJuUW9ZVzF2ZFc1ME9pQjFhVzUwTmpRcE9pQjJiMmxrSUhzS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQnlaWFIxY200S0Nnb3ZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk9rRnlZelU0VG1aa1NXNXpkR0Z1WTJWTmIyTnJMbk5sZEVaaGFXeDFjbVZiY205MWRHbHVaMTBvS1NBdFBpQjJiMmxrT2dwelpYUkdZV2xzZFhKbE9nb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUxTmdvZ0lDQWdMeThnYzJWMFJtRnBiSFZ5WlNobVlXbHNVSEpwWTJVNklHSnZiMnhsWVc0c0lHWmhhV3hTWlc1bGR6b2dZbTl2YkdWaGJpazZJSFp2YVdRZ2V3b2dJQ0FnZEhodVlTQkJjSEJzYVdOaGRHbHZia0Z5WjNNZ01Rb2dJQ0FnWkhWd0NpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQTlQUW9nSUNBZ1lYTnpaWEowSUM4dklHbHVkbUZzYVdRZ2JuVnRZbVZ5SUc5bUlHSjVkR1Z6SUdadmNpQmhjbU0wTG1KdmIyd0tJQ0FnSUdsdWRHTmZNQ0F2THlBd0NpQWdJQ0JuWlhSaWFYUUtJQ0FnSUhSNGJtRWdRWEJ3YkdsallYUnBiMjVCY21keklESUtJQ0FnSUdSMWNBb2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1aWIyOXNDaUFnSUNCcGJuUmpYekFnTHk4Z01Bb2dJQ0FnWjJWMFltbDBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRBd0NpQWdJQ0F2THlCbVlXbHNVSEpwWTJVZ1BTQkhiRzlpWVd4VGRHRjBaVHhpYjI5c1pXRnVQaWg3SUd0bGVUb2dKMlpoYVd4ZmNISnBZMlVuSUgwcENpQWdJQ0JpZVhSbFl5QTBJQzh2SUNKbVlXbHNYM0J5YVdObElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUxTndvZ0lDQWdMeThnZEdocGN5NW1ZV2xzVUhKcFkyVXVkbUZzZFdVZ1BTQm1ZV2xzVUhKcFkyVUtJQ0FnSUhWdVkyOTJaWElnTWdvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hNREVLSUNBZ0lDOHZJR1poYVd4U1pXNWxkeUE5SUVkc2IySmhiRk4wWVhSbFBHSnZiMnhsWVc0K0tIc2dhMlY1T2lBblptRnBiRjl5Wlc1bGR5Y2dmU2tLSUNBZ0lHSjVkR1ZqSURVZ0x5OGdJbVpoYVd4ZmNtVnVaWGNpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UVTRDaUFnSUNBdkx5QjBhR2x6TG1aaGFXeFNaVzVsZHk1MllXeDFaU0E5SUdaaGFXeFNaVzVsZHdvZ0lDQWdjM2RoY0FvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hOVFlLSUNBZ0lDOHZJSE5sZEVaaGFXeDFjbVVvWm1GcGJGQnlhV05sT2lCaWIyOXNaV0Z1TENCbVlXbHNVbVZ1WlhjNklHSnZiMnhsWVc0cE9pQjJiMmxrSUhzS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQnlaWFIxY200S0Nnb3ZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk9rRnlZelU0VG1aa1NXNXpkR0Z1WTJWTmIyTnJMbWRsZEZKbGJtVjNVSEpwWTJWYmNtOTFkR2x1WjEwb0tTQXRQaUIyYjJsa09ncG5aWFJTWlc1bGQxQnlhV05sT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRTJNZ29nSUNBZ0x5OGdZWE56WlhKMEtDRjBhR2x6TG1aaGFXeFFjbWxqWlM1MllXeDFaU2tLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRBd0NpQWdJQ0F2THlCbVlXbHNVSEpwWTJVZ1BTQkhiRzlpWVd4VGRHRjBaVHhpYjI5c1pXRnVQaWg3SUd0bGVUb2dKMlpoYVd4ZmNISnBZMlVuSUgwcENpQWdJQ0JpZVhSbFl5QTBJQzh2SUNKbVlXbHNYM0J5YVdObElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUyTWdvZ0lDQWdMeThnWVhOelpYSjBLQ0YwYUdsekxtWmhhV3hRY21salpTNTJZV3gxWlNrS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMFgyVjRDaUFnSUNCaGMzTmxjblFnTHk4Z1kyaGxZMnNnUjJ4dlltRnNVM1JoZEdVZ1pYaHBjM1J6Q2lBZ0lDQWhDaUFnSUNCaGMzTmxjblFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE5qTUtJQ0FnSUM4dklISmxkSFZ5YmlCMGFHbHpMbkJ5YVdObExuWmhiSFZsQ2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2prMUNpQWdJQ0F2THlCd2NtbGpaU0E5SUVkc2IySmhiRk4wWVhSbFBIVnBiblEyTkQ0b2V5QnJaWGs2SUNkMFpYTjBYM0J5YVdObEp5QjlLUW9nSUNBZ1lubDBaV05mTUNBdkx5QWlkR1Z6ZEY5d2NtbGpaU0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE5qTUtJQ0FnSUM4dklISmxkSFZ5YmlCMGFHbHpMbkJ5YVdObExuWmhiSFZsQ2lBZ0lDQmhjSEJmWjJ4dlltRnNYMmRsZEY5bGVBb2dJQ0FnWVhOelpYSjBJQzh2SUdOb1pXTnJJRWRzYjJKaGJGTjBZWFJsSUdWNGFYTjBjd29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFMk1Rb2dJQ0FnTHk4Z1oyVjBVbVZ1WlhkUWNtbGpaU2dwT2lCMWFXNTBOalFnZXdvZ0lDQWdhWFJ2WWdvZ0lDQWdjSFZ6YUdKNWRHVnpJREI0TVRVeFpqZGpOelVLSUNBZ0lITjNZWEFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdiRzluQ2lBZ0lDQnBiblJqWHpFZ0x5OGdNUW9nSUNBZ2NtVjBkWEp1Q2dvS0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pwQmNtTTFPRTVtWkVsdWMzUmhibU5sVFc5amF5NXlaVzVsZDF0eWIzVjBhVzVuWFNncElDMCtJSFp2YVdRNkNuSmxibVYzT2dvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRTJOZ29nSUNBZ0x5OGdjbVZ1Wlhjb2NHRjViV1Z1ZERvZ1ozUjRiaTVRWVhsdFpXNTBWSGh1S1RvZ2RtOXBaQ0I3Q2lBZ0lDQjBlRzRnUjNKdmRYQkpibVJsZUFvZ0lDQWdhVzUwWTE4eElDOHZJREVLSUNBZ0lDMEtJQ0FnSUdSMWNBb2dJQ0FnWjNSNGJuTWdWSGx3WlVWdWRXMEtJQ0FnSUdsdWRHTmZNU0F2THlCd1lYa0tJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnZEhKaGJuTmhZM1JwYjI0Z2RIbHdaU0JwY3lCd1lYa0tJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TmpjS0lDQWdJQzh2SUdGemMyVnlkQ2doZEdocGN5NW1ZV2xzVW1WdVpYY3VkbUZzZFdVcENpQWdJQ0JwYm5Salh6QWdMeThnTUFvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRXdNUW9nSUNBZ0x5OGdabUZwYkZKbGJtVjNJRDBnUjJ4dlltRnNVM1JoZEdVOFltOXZiR1ZoYmo0b2V5QnJaWGs2SUNkbVlXbHNYM0psYm1WM0p5QjlLUW9nSUNBZ1lubDBaV01nTlNBdkx5QWlabUZwYkY5eVpXNWxkeUlLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE5qY0tJQ0FnSUM4dklHRnpjMlZ5ZENnaGRHaHBjeTVtWVdsc1VtVnVaWGN1ZG1Gc2RXVXBDaUFnSUNCaGNIQmZaMnh2WW1Gc1gyZGxkRjlsZUFvZ0lDQWdZWE56WlhKMElDOHZJR05vWldOcklFZHNiMkpoYkZOMFlYUmxJR1Y0YVhOMGN3b2dJQ0FnSVFvZ0lDQWdZWE56WlhKMENpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNVFk0Q2lBZ0lDQXZMeUJoYzNObGNuUW9jR0Y1YldWdWRDNXpaVzVrWlhJZ1BUMDlJRlI0Ymk1elpXNWtaWElwQ2lBZ0lDQmtkWEFLSUNBZ0lHZDBlRzV6SUZObGJtUmxjZ29nSUNBZ2RIaHVJRk5sYm1SbGNnb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUyT1FvZ0lDQWdMeThnWVhOelpYSjBLSEJoZVcxbGJuUXVjbVZqWldsMlpYSWdQVDA5SUVkc2IySmhiQzVqZFhKeVpXNTBRWEJ3YkdsallYUnBiMjVCWkdSeVpYTnpLUW9nSUNBZ1pIVndDaUFnSUNCbmRIaHVjeUJTWldObGFYWmxjZ29nSUNBZ1oyeHZZbUZzSUVOMWNuSmxiblJCY0hCc2FXTmhkR2x2YmtGa1pISmxjM01LSUNBZ0lEMDlDaUFnSUNCaGMzTmxjblFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE56QUtJQ0FnSUM4dklHRnpjMlZ5ZENod1lYbHRaVzUwTG1GdGIzVnVkQ0E5UFQwZ2RHaHBjeTV3Y21salpTNTJZV3gxWlNrS0lDQWdJR2QwZUc1eklFRnRiM1Z1ZEFvZ0lDQWdhVzUwWTE4d0lDOHZJREFLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pvNU5Rb2dJQ0FnTHk4Z2NISnBZMlVnUFNCSGJHOWlZV3hUZEdGMFpUeDFhVzUwTmpRK0tIc2dhMlY1T2lBbmRHVnpkRjl3Y21salpTY2dmU2tLSUNBZ0lHSjVkR1ZqWHpBZ0x5OGdJblJsYzNSZmNISnBZMlVpQ2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UY3dDaUFnSUNBdkx5QmhjM05sY25Rb2NHRjViV1Z1ZEM1aGJXOTFiblFnUFQwOUlIUm9hWE11Y0hKcFkyVXVkbUZzZFdVcENpQWdJQ0JoY0hCZloyeHZZbUZzWDJkbGRGOWxlQW9nSUNBZ1lYTnpaWEowSUM4dklHTm9aV05ySUVkc2IySmhiRk4wWVhSbElHVjRhWE4wY3dvZ0lDQWdaR2xuSURFS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzVPQW9nSUNBZ0x5OGdiR0Z6ZEZCaGVXMWxiblFnUFNCSGJHOWlZV3hUZEdGMFpUeDFhVzUwTmpRK0tIc2dhMlY1T2lBbmJHRnpkRjl3WVhsdFpXNTBKeUI5S1FvZ0lDQWdZbmwwWldNZ09DQXZMeUFpYkdGemRGOXdZWGx0Wlc1MElnb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUzTVFvZ0lDQWdMeThnZEdocGN5NXNZWE4wVUdGNWJXVnVkQzUyWVd4MVpTQTlJSEJoZVcxbGJuUXVZVzF2ZFc1MENpQWdJQ0J6ZDJGd0NpQWdJQ0JoY0hCZloyeHZZbUZzWDNCMWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakUzTWdvZ0lDQWdMeThnZEdocGN5NXlaVzVsZDBOdmRXNTBMblpoYkhWbElDczlJREVLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02T1RjS0lDQWdJQzh2SUhKbGJtVjNRMjkxYm5RZ1BTQkhiRzlpWVd4VGRHRjBaVHgxYVc1ME5qUStLSHNnYTJWNU9pQW5jbVZ1WlhkZlkyOTFiblFuSUgwcENpQWdJQ0JpZVhSbFkxOHlJQzh2SUNKeVpXNWxkMTlqYjNWdWRDSUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TnpJS0lDQWdJQzh2SUhSb2FYTXVjbVZ1WlhkRGIzVnVkQzUyWVd4MVpTQXJQU0F4Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYMmRsZEY5bGVBb2dJQ0FnWVhOelpYSjBJQzh2SUdOb1pXTnJJRWRzYjJKaGJGTjBZWFJsSUdWNGFYTjBjd29nSUNBZ2FXNTBZMTh4SUM4dklERUtJQ0FnSUNzS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6bzVOd29nSUNBZ0x5OGdjbVZ1WlhkRGIzVnVkQ0E5SUVkc2IySmhiRk4wWVhSbFBIVnBiblEyTkQ0b2V5QnJaWGs2SUNkeVpXNWxkMTlqYjNWdWRDY2dmU2tLSUNBZ0lHSjVkR1ZqWHpJZ0x5OGdJbkpsYm1WM1gyTnZkVzUwSWdvZ0lDQWdMeThnYzIxaGNuUmZZMjl1ZEhKaFkzUnpMMkZ5WXpVNEwzQnNkV2RwYm5NdmJtWmtMMkYxZEc4dGNtVnVaWGN0Ylc5amF5NWhiR2R2TG5Sek9qRTNNZ29nSUNBZ0x5OGdkR2hwY3k1eVpXNWxkME52ZFc1MExuWmhiSFZsSUNzOUlERUtJQ0FnSUhOM1lYQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRZMkNpQWdJQ0F2THlCeVpXNWxkeWh3WVhsdFpXNTBPaUJuZEhodUxsQmhlVzFsYm5SVWVHNHBPaUIyYjJsa0lIc0tJQ0FnSUdsdWRHTmZNU0F2THlBeENpQWdJQ0J5WlhSMWNtNEtDZ292THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPa0Z5WXpVNFRtWmtTVzV6ZEdGdVkyVk5iMk5yTG05bVptVnlSbTl5VTJGc1pWdHliM1YwYVc1blhTZ3BJQzArSUhadmFXUTZDbTltWm1WeVJtOXlVMkZzWlRvS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hOelVLSUNBZ0lDOHZJRzltWm1WeVJtOXlVMkZzWlNoZmMyVnNiRUZ0YjNWdWREb2dkV2x1ZERZMExDQmZjbVZ6WlhKMlpXUkdiM0k2SUVGalkyOTFiblFwT2lCMmIybGtJSHNLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREVLSUNBZ0lHeGxiZ29nSUNBZ2FXNTBZMTh5SUM4dklEZ0tJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVkV2x1ZERZMENpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBeUNpQWdJQ0JzWlc0S0lDQWdJR2x1ZEdOZk15QXZMeUF6TWdvZ0lDQWdQVDBLSUNBZ0lHRnpjMlZ5ZENBdkx5QnBiblpoYkdsa0lHNTFiV0psY2lCdlppQmllWFJsY3lCbWIzSWdZWEpqTkM1emRHRjBhV05mWVhKeVlYazhZWEpqTkM1MWFXNTBPQ3dnTXpJK0NpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNVGMyQ2lBZ0lDQXZMeUIwYUdsekxtOTNibVZ5YzJocGNFTmhiR3h6TG5aaGJIVmxJQ3M5SURFS0lDQWdJR2x1ZEdOZk1DQXZMeUF3Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk9Ua0tJQ0FnSUM4dklHOTNibVZ5YzJocGNFTmhiR3h6SUQwZ1IyeHZZbUZzVTNSaGRHVThkV2x1ZERZMFBpaDdJR3RsZVRvZ0oyOTNibVZ5YzJocGNGOWpZV3hzY3ljZ2ZTa0tJQ0FnSUdKNWRHVmpYek1nTHk4Z0ltOTNibVZ5YzJocGNGOWpZV3hzY3lJS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hOellLSUNBZ0lDOHZJSFJvYVhNdWIzZHVaWEp6YUdsd1EyRnNiSE11ZG1Gc2RXVWdLejBnTVFvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUdGemMyVnlkQ0F2THlCamFHVmpheUJIYkc5aVlXeFRkR0YwWlNCbGVHbHpkSE1LSUNBZ0lHbHVkR05mTVNBdkx5QXhDaUFnSUNBckNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZPVGtLSUNBZ0lDOHZJRzkzYm1WeWMyaHBjRU5oYkd4eklEMGdSMnh2WW1Gc1UzUmhkR1U4ZFdsdWREWTBQaWg3SUd0bGVUb2dKMjkzYm1WeWMyaHBjRjlqWVd4c2N5Y2dmU2tLSUNBZ0lHSjVkR1ZqWHpNZ0x5OGdJbTkzYm1WeWMyaHBjRjlqWVd4c2N5SUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TnpZS0lDQWdJQzh2SUhSb2FYTXViM2R1WlhKemFHbHdRMkZzYkhNdWRtRnNkV1VnS3owZ01Rb2dJQ0FnYzNkaGNBb2dJQ0FnWVhCd1gyZHNiMkpoYkY5d2RYUUtJQ0FnSUM4dklITnRZWEowWDJOdmJuUnlZV04wY3k5aGNtTTFPQzl3YkhWbmFXNXpMMjVtWkM5aGRYUnZMWEpsYm1WM0xXMXZZMnN1WVd4bmJ5NTBjem94TnpVS0lDQWdJQzh2SUc5bVptVnlSbTl5VTJGc1pTaGZjMlZzYkVGdGIzVnVkRG9nZFdsdWREWTBMQ0JmY21WelpYSjJaV1JHYjNJNklFRmpZMjkxYm5RcE9pQjJiMmxrSUhzS0lDQWdJR2x1ZEdOZk1TQXZMeUF4Q2lBZ0lDQnlaWFIxY200S0Nnb3ZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk9rRnlZelU0VG1aa1NXNXpkR0Z1WTJWTmIyTnJMbkIxY21Ob1lYTmxXM0p2ZFhScGJtZGRLQ2tnTFQ0Z2RtOXBaRG9LY0hWeVkyaGhjMlU2Q2lBZ0lDQXZMeUJ6YldGeWRGOWpiMjUwY21GamRITXZZWEpqTlRndmNHeDFaMmx1Y3k5dVptUXZZWFYwYnkxeVpXNWxkeTF0YjJOckxtRnNaMjh1ZEhNNk1UYzVDaUFnSUNBdkx5QndkWEpqYUdGelpTaHdZWGx0Wlc1ME9pQm5kSGh1TGxCaGVXMWxiblJVZUc0cE9pQjJiMmxrSUhzS0lDQWdJSFI0YmlCSGNtOTFjRWx1WkdWNENpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdMUW9nSUNBZ1pIVndDaUFnSUNCbmRIaHVjeUJVZVhCbFJXNTFiUW9nSUNBZ2FXNTBZMTh4SUM4dklIQmhlUW9nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCMGNtRnVjMkZqZEdsdmJpQjBlWEJsSUdseklIQmhlUW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFNE1Bb2dJQ0FnTHk4Z1lYTnpaWEowS0hCaGVXMWxiblF1YzJWdVpHVnlJRDA5UFNCVWVHNHVjMlZ1WkdWeUtRb2dJQ0FnWkhWd0NpQWdJQ0JuZEhodWN5QlRaVzVrWlhJS0lDQWdJR1IxY0FvZ0lDQWdkSGh1SUZObGJtUmxjZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFNE1Rb2dJQ0FnTHk4Z1lYTnpaWEowS0hCaGVXMWxiblF1Y21WalpXbDJaWElnUFQwOUlFZHNiMkpoYkM1amRYSnlaVzUwUVhCd2JHbGpZWFJwYjI1QlpHUnlaWE56S1FvZ0lDQWdaR2xuSURFS0lDQWdJR2QwZUc1eklGSmxZMlZwZG1WeUNpQWdJQ0JuYkc5aVlXd2dRM1Z5Y21WdWRFRndjR3hwWTJGMGFXOXVRV1JrY21WemN3b2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRBb2dJQ0FnTHk4Z2MyMWhjblJmWTI5dWRISmhZM1J6TDJGeVl6VTRMM0JzZFdkcGJuTXZibVprTDJGMWRHOHRjbVZ1WlhjdGJXOWpheTVoYkdkdkxuUnpPakU0TWdvZ0lDQWdMeThnWVhOelpYSjBLSEJoZVcxbGJuUXVZVzF2ZFc1MElEMDlQU0JpZEc5cEtIUm9hWE11YzJGc1pVRnRiM1Z1ZEM1MllXeDFaU2twQ2lBZ0lDQnpkMkZ3Q2lBZ0lDQm5kSGh1Y3lCQmJXOTFiblFLSUNBZ0lHbHVkR05mTUNBdkx5QXdDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRBeUNpQWdJQ0F2THlCellXeGxRVzF2ZFc1MElEMGdSMnh2WW1Gc1UzUmhkR1U4WW5sMFpYTStLSHNnYTJWNU9pQk9Sa1JIYkc5aVlXeFRkR0YwWlV0bGVWTmhiR1ZCYlc5MWJuUkxaWGtnZlNrS0lDQWdJR0o1ZEdWaklERXdJQzh2SUNKcExuTmxiR3hoYlhRaUNpQWdJQ0F2THlCemJXRnlkRjlqYjI1MGNtRmpkSE12WVhKak5UZ3ZjR3gxWjJsdWN5OXVabVF2WVhWMGJ5MXlaVzVsZHkxdGIyTnJMbUZzWjI4dWRITTZNVGd5Q2lBZ0lDQXZMeUJoYzNObGNuUW9jR0Y1YldWdWRDNWhiVzkxYm5RZ1BUMDlJR0owYjJrb2RHaHBjeTV6WVd4bFFXMXZkVzUwTG5aaGJIVmxLU2tLSUNBZ0lHRndjRjluYkc5aVlXeGZaMlYwWDJWNENpQWdJQ0JoYzNObGNuUWdMeThnWTJobFkyc2dSMnh2WW1Gc1UzUmhkR1VnWlhocGMzUnpDaUFnSUNCaWRHOXBDaUFnSUNBOVBRb2dJQ0FnWVhOelpYSjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02T1RNS0lDQWdJQzh2SUc5M2JtVnlJRDBnUjJ4dlltRnNVM1JoZEdVOFFXTmpiM1Z1ZEQ0b2V5QnJaWGs2SUU1R1JFZHNiMkpoYkZOMFlYUmxTMlY1VDNkdVpYSWdmU2tLSUNBZ0lHSjVkR1ZqWHpFZ0x5OGdJbWt1YjNkdVpYSXVZU0lLSUNBZ0lDOHZJSE50WVhKMFgyTnZiblJ5WVdOMGN5OWhjbU0xT0M5d2JIVm5hVzV6TDI1bVpDOWhkWFJ2TFhKbGJtVjNMVzF2WTJzdVlXeG5ieTUwY3pveE9ETUtJQ0FnSUM4dklIUm9hWE11YjNkdVpYSXVkbUZzZFdVZ1BTQndZWGx0Wlc1MExuTmxibVJsY2dvZ0lDQWdjM2RoY0FvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUhOdFlYSjBYMk52Ym5SeVlXTjBjeTloY21NMU9DOXdiSFZuYVc1ekwyNW1aQzloZFhSdkxYSmxibVYzTFcxdlkyc3VZV3huYnk1MGN6b3hPRFFLSUNBZ0lDOHZJSFJvYVhNdWNIVnlZMmhoYzJWRGIzVnVkQzUyWVd4MVpTQXJQU0F4Q2lBZ0lDQnBiblJqWHpBZ0x5OGdNQW9nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFd013b2dJQ0FnTHk4Z2NIVnlZMmhoYzJWRGIzVnVkQ0E5SUVkc2IySmhiRk4wWVhSbFBIVnBiblEyTkQ0b2V5QnJaWGs2SUNkd2RYSmphR0Z6WlY5amIzVnVkQ2NnZlNrS0lDQWdJR0o1ZEdWaklEa2dMeThnSW5CMWNtTm9ZWE5sWDJOdmRXNTBJZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFNE5Bb2dJQ0FnTHk4Z2RHaHBjeTV3ZFhKamFHRnpaVU52ZFc1MExuWmhiSFZsSUNzOUlERUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZloyVjBYMlY0Q2lBZ0lDQmhjM05sY25RZ0x5OGdZMmhsWTJzZ1IyeHZZbUZzVTNSaGRHVWdaWGhwYzNSekNpQWdJQ0JwYm5Salh6RWdMeThnTVFvZ0lDQWdLd29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFd013b2dJQ0FnTHk4Z2NIVnlZMmhoYzJWRGIzVnVkQ0E5SUVkc2IySmhiRk4wWVhSbFBIVnBiblEyTkQ0b2V5QnJaWGs2SUNkd2RYSmphR0Z6WlY5amIzVnVkQ2NnZlNrS0lDQWdJR0o1ZEdWaklEa2dMeThnSW5CMWNtTm9ZWE5sWDJOdmRXNTBJZ29nSUNBZ0x5OGdjMjFoY25SZlkyOXVkSEpoWTNSekwyRnlZelU0TDNCc2RXZHBibk12Ym1aa0wyRjFkRzh0Y21WdVpYY3RiVzlqYXk1aGJHZHZMblJ6T2pFNE5Bb2dJQ0FnTHk4Z2RHaHBjeTV3ZFhKamFHRnpaVU52ZFc1MExuWmhiSFZsSUNzOUlERUtJQ0FnSUhOM1lYQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QnpiV0Z5ZEY5amIyNTBjbUZqZEhNdllYSmpOVGd2Y0d4MVoybHVjeTl1Wm1RdllYVjBieTF5Wlc1bGR5MXRiMk5yTG1Gc1oyOHVkSE02TVRjNUNpQWdJQ0F2THlCd2RYSmphR0Z6WlNod1lYbHRaVzUwT2lCbmRIaHVMbEJoZVcxbGJuUlVlRzRwT2lCMmIybGtJSHNLSUNBZ0lHbHVkR05mTVNBdkx5QXhDaUFnSUNCeVpYUjFjbTRLIiwiY2xlYXIiOiJJM0J5WVdkdFlTQjJaWEp6YVc5dUlERXhDaU53Y21GbmJXRWdkSGx3WlhSeVlXTnJJR1poYkhObENnb3ZMeUJBWVd4bmIzSmhibVJtYjNWdVpHRjBhVzl1TDJGc1oyOXlZVzVrTFhSNWNHVnpZM0pwY0hRdlltRnpaUzFqYjI1MGNtRmpkQzVrTG5Sek9qcENZWE5sUTI5dWRISmhZM1F1WTJ4bFlYSlRkR0YwWlZCeWIyZHlZVzBvS1NBdFBpQjFhVzUwTmpRNkNtMWhhVzQ2Q2lBZ0lDQndkWE5vYVc1MElERUtJQ0FnSUhKbGRIVnliZ289In0sImJ5dGVDb2RlIjp7ImFwcHJvdmFsIjoiQ3lBRUFBRUlJQ1lMQ25SbGMzUmZjSEpwWTJVSmFTNXZkMjVsY2k1aEMzSmxibVYzWDJOdmRXNTBEMjkzYm1WeWMyaHBjRjlqWVd4c2N3cG1ZV2xzWDNCeWFXTmxDbVpoYVd4ZmNtVnVaWGNHYVM1dVlXMWxFR2t1Wlhod2FYSmhkR2x2YmxScGJXVU1iR0Z6ZEY5d1lYbHRaVzUwRG5CMWNtTm9ZWE5sWDJOdmRXNTBDV2t1YzJWc2JHRnRkREVaRkVReEdFRUFYSUlNQk85Z0tpc0VadmZlMXdSazVoZ1NCRTA5cTQ4RUpLdk5JQVNvMGdXaUJETnJmYlVFRXFHQUF3UlE5SkRDQkhmOVczUUVVSGJaeWdTamtxNkNOaG9Bamd3QVpBQzFBTXdBMlFEcEFRWUJGQUVrQVVNQldnR1NBYXNBZ0FTRHZuY05OaG9BamdFQUFRQTJHZ0ZKSWxtQkFnaExBUlVTUkZjQ0FEWWFBa2tWSlJKRU5ob0RTUlVrRWtRWE5ob0VTUlVrRWtRWEp3WlBCR2NwVHdOblRCWW5CMHhuS0V4bktpSm5Kd2dpWnlzaVp5Y0VJbWNuQlNKbkp3a2laeU5ETmhvQlNTSlpnUUlJU3dFVkVrUlhBZ0EyR2dKSkZTVVNSRFlhQTBrVkpCSkVGellhQkVrVkpCSkVGeWNHVHdSbktVOERaMHdXSndkTVp5aE1aeW9pWnljSUltY3JJbWNuQkNKbkp3VWlaeU5ETmhvQlNTSlpnUUlJU3dFVkVrUlhBZ0FuQmt4bkkwTTJHZ0ZKRlNVU1JDbE1aeU5ETmhvQlNSVWtFa1FYRmljSFRHY2pRellhQVVrVkpCSkVGeGFBRFdrdWNHRnlaVzUwUVhCd1NVUk1aeU5ETmhvQlNSVWtFa1FYS0V4bkkwTTJHZ0ZKRlNRU1JCY1dKd3BNWnlORE5ob0JTUlVqRWtRaVV6WWFBa2tWSXhKRUlsTW5CRThDWnljRlRHY2pReUluQkdWRUZFUWlLR1ZFRm9BRUZSOThkVXhRc0NORE1SWWpDVWs0RUNNU1JDSW5CV1ZFRkVSSk9BQXhBQkpFU1RnSE1nb1NSRGdJSWlobFJFc0JFa1FuQ0V4bklpcGxSQ01JS2t4bkkwTTJHZ0VWSkJKRU5ob0NGU1VTUkNJclpVUWpDQ3RNWnlORE1SWWpDVWs0RUNNU1JFazRBRWt4QUJKRVN3RTRCeklLRWtSTU9BZ2lKd3BsUkJjU1JDbE1aeUluQ1dWRUl3Z25DVXhuSTBNPSIsImNsZWFyIjoiQzRFQlF3PT0ifSwiY29tcGlsZXJJbmZvIjp7ImNvbXBpbGVyIjoicHV5YSIsImNvbXBpbGVyVmVyc2lvbiI6eyJtYWpvciI6NSwibWlub3IiOjEwLCJwYXRjaCI6MSwiY29tbWl0SGFzaCI6bnVsbH19LCJldmVudHMiOltdLCJ0ZW1wbGF0ZVZhcmlhYmxlcyI6e30sInNjcmF0Y2hWYXJpYWJsZXMiOnt9fQ==";
    }

}

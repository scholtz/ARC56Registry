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

namespace Arc56.Generated.CosmicMorpheus.cozmc.MockBeacon_5ebb5c14
{


    public class MockBeaconProxy : ProxyBase
    {
        public override AppDescriptionArc56 App { get; set; }

        public MockBeaconProxy(DefaultApi defaultApi, ulong appId) : base(defaultApi, appId)
        {
            App = Newtonsoft.Json.JsonConvert.DeserializeObject<AVM.ClientGenerator.ABI.ARC56.AppDescriptionArc56>(Encoding.UTF8.GetString(Convert.FromBase64String(_ARC56DATA))) ?? throw new Exception("Error reading ARC56 data");

        }

        public class Structs
        {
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
        /// <param name="round"> </param>
        /// <param name="value"> </param>
        public async Task Submit(ulong round, byte[] value, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 133, 2, 209, 127 };
            var roundAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); roundAbi.From(round);
            var valueAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); valueAbi.From(value);

            var result = await base.CallApp(new List<object> { abiHandle, roundAbi, valueAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        public async Task<List<Transaction>> Submit_Transactions(ulong round, byte[] value, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 133, 2, 209, 127 };
            var roundAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); roundAbi.From(round);
            var valueAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); valueAbi.From(value);

            return await base.MakeTransactionList(new List<object> { abiHandle, roundAbi, valueAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

        }

        ///<summary>
        ///
        ///</summary>
        /// <param name="round"> </param>
        /// <param name="user_data"> </param>
        public async Task<byte[]> MustGet(ulong round, byte[] user_data, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 71, 194, 12, 35 };
            var roundAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); roundAbi.From(round);
            var user_dataAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); user_dataAbi.From(user_data);

            var result = await base.CallApp(new List<object> { abiHandle, roundAbi, user_dataAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);
            var lastLogBytes = result.Last();
            if (lastLogBytes.Length < 4 || lastLogBytes[0] != 21 || lastLogBytes[1] != 31 || lastLogBytes[2] != 124 || lastLogBytes[3] != 117) throw new Exception("Invalid ABI handle");
            var lastLogReturnData = lastLogBytes.Skip(4).ToArray();
            var returnValueObj = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte");
            returnValueObj.Decode(lastLogReturnData);
            return returnValueObj.ToByteArray();

        }

        public async Task<List<Transaction>> MustGet_Transactions(ulong round, byte[] user_data, Account _tx_sender, ulong? _tx_fee, string _tx_note = "", ulong _tx_roundValidity = 1000, List<BoxRef>? _tx_boxes = null, List<Transaction>? _tx_transactions = null, List<ulong>? _tx_assets = null, List<ulong>? _tx_apps = null, List<Address>? _tx_accounts = null, AVM.ClientGenerator.Core.OnCompleteType _tx_callType = AVM.ClientGenerator.Core.OnCompleteType.NoOp)
        {
            _tx_boxes ??= new List<BoxRef>();
            _tx_transactions ??= new List<Transaction>();
            _tx_assets ??= new List<ulong>();
            _tx_apps ??= new List<ulong>();
            _tx_accounts ??= new List<Address>();
            byte[] abiHandle = { 71, 194, 12, 35 };
            var roundAbi = new AVM.ClientGenerator.ABI.ARC4.Types.UInt64(); roundAbi.From(round);
            var user_dataAbi = new AVM.ClientGenerator.ABI.ARC4.Types.VariableArray<AVM.ClientGenerator.ABI.ARC4.Types.Byte>("byte"); user_dataAbi.From(user_data);

            return await base.MakeTransactionList(new List<object> { abiHandle, roundAbi, user_dataAbi }, _tx_fee: _tx_fee, _tx_callType: _tx_callType, _tx_roundValidity: _tx_roundValidity, _tx_note: _tx_note, _tx_sender: _tx_sender, _tx_transactions: _tx_transactions, _tx_apps: _tx_apps, _tx_assets: _tx_assets, _tx_accounts: _tx_accounts, _tx_boxes: _tx_boxes);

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
        protected string _ARC56DATA = "eyJhcmNzIjpbMjIsMjhdLCJuYW1lIjoiTW9ja0JlYWNvbiIsImRlc2MiOm51bGwsIm5ldHdvcmtzIjp7fSwic3RydWN0cyI6e30sIk1ldGhvZHMiOlt7Im5hbWUiOiJjcmVhdGUiLCJkZXNjIjpudWxsLCJhcmdzIjpbXSwicmV0dXJucyI6eyJ0eXBlIjoidm9pZCIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbIk5vT3AiXSwiY2FsbCI6W119LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX0seyJuYW1lIjoic3VibWl0IiwiZGVzYyI6bnVsbCwiYXJncyI6W3sidHlwZSI6InVpbnQ2NCIsInN0cnVjdCI6bnVsbCwibmFtZSI6InJvdW5kIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfSx7InR5cGUiOiJieXRlW10iLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJ2YWx1ZSIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH1dLCJyZXR1cm5zIjp7InR5cGUiOiJ2b2lkIiwic3RydWN0IjpudWxsLCJkZXNjIjpudWxsfSwiYWN0aW9ucyI6eyJjcmVhdGUiOltdLCJjYWxsIjpbIk5vT3AiXX0sInJlYWRvbmx5IjpmYWxzZSwiZXZlbnRzIjpbXSwicmVjb21tZW5kYXRpb25zIjp7ImlubmVyVHJhbnNhY3Rpb25Db3VudCI6bnVsbCwiYm94ZXMiOm51bGwsImFjY291bnRzIjpudWxsLCJhcHBzIjpudWxsLCJhc3NldHMiOm51bGx9fSx7Im5hbWUiOiJtdXN0X2dldCIsImRlc2MiOm51bGwsImFyZ3MiOlt7InR5cGUiOiJ1aW50NjQiLCJzdHJ1Y3QiOm51bGwsIm5hbWUiOiJyb3VuZCIsImRlc2MiOm51bGwsImRlZmF1bHRWYWx1ZSI6bnVsbH0seyJ0eXBlIjoiYnl0ZVtdIiwic3RydWN0IjpudWxsLCJuYW1lIjoidXNlcl9kYXRhIiwiZGVzYyI6bnVsbCwiZGVmYXVsdFZhbHVlIjpudWxsfV0sInJldHVybnMiOnsidHlwZSI6ImJ5dGVbXSIsInN0cnVjdCI6bnVsbCwiZGVzYyI6bnVsbH0sImFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6WyJOb09wIl19LCJyZWFkb25seSI6ZmFsc2UsImV2ZW50cyI6W10sInJlY29tbWVuZGF0aW9ucyI6eyJpbm5lclRyYW5zYWN0aW9uQ291bnQiOm51bGwsImJveGVzIjpudWxsLCJhY2NvdW50cyI6bnVsbCwiYXBwcyI6bnVsbCwiYXNzZXRzIjpudWxsfX1dLCJzdGF0ZSI6eyJzY2hlbWEiOnsiZ2xvYmFsIjp7ImludHMiOjAsImJ5dGVzIjo2NH0sImxvY2FsIjp7ImludHMiOjAsImJ5dGVzIjowfX0sImtleXMiOnsiZ2xvYmFsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJrZXkiOiIifSwibG9jYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsImtleSI6IiJ9fSwibWFwcyI6eyJnbG9iYWwiOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH0sImxvY2FsIjp7ImRlc2MiOm51bGwsImtleVR5cGUiOiIiLCJ2YWx1ZVR5cGUiOiIiLCJwcmVmaXgiOm51bGx9LCJib3giOnsiZGVzYyI6bnVsbCwia2V5VHlwZSI6IiIsInZhbHVlVHlwZSI6IiIsInByZWZpeCI6bnVsbH19fSwiYmFyZUFjdGlvbnMiOnsiY3JlYXRlIjpbXSwiY2FsbCI6W119LCJzb3VyY2VJbmZvIjp7ImFwcHJvdmFsIjp7InNvdXJjZUluZm8iOlt7InBjIjpbMTA5XSwiZXJyb3JNZXNzYWdlIjoiYSB2YWx1ZSBpcyAzMiBieXRlcyIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6Wzc5LDI0NV0sImVycm9yTWVzc2FnZSI6ImludmFsaWQgYXJyYXkgbGVuZ3RoIGhlYWRlciIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6Wzg3LDI1M10sImVycm9yTWVzc2FnZSI6ImludmFsaWQgbnVtYmVyIG9mIGJ5dGVzIGZvciBhcmM0LmR5bmFtaWNfYXJyYXk8YXJjNC51aW50OD4iLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls3MSwyMzhdLCJlcnJvck1lc3NhZ2UiOiJpbnZhbGlkIG51bWJlciBvZiBieXRlcyBmb3IgYXJjNC51aW50NjQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOls5OV0sImVycm9yTWVzc2FnZSI6Im9ubHkgdGhlIGNyZWF0b3IgcG9zdHMgdmFsdWVzIiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfSx7InBjIjpbMTA1XSwiZXJyb3JNZXNzYWdlIjoicm91bmQgbXVzdCBiZSBhIG11bHRpcGxlIG9mIDgiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsxMzBdLCJlcnJvck1lc3NhZ2UiOiJyb3VuZHMgbXVzdCBnbyB1cCIsInRlYWwiOm51bGwsInNvdXJjZSI6bnVsbH0seyJwYyI6WzI3NF0sImVycm9yTWVzc2FnZSI6InRoYXQgcm91bmQgaGFzIG5vdCBiZWVuIHBvc3RlZCB5ZXQiLCJ0ZWFsIjpudWxsLCJzb3VyY2UiOm51bGx9LHsicGMiOlsyODBdLCJlcnJvck1lc3NhZ2UiOiJ0aGF0IHJvdW5kIGlzIG5vIGxvbmdlciBrZXB0IiwidGVhbCI6bnVsbCwic291cmNlIjpudWxsfV0sInBjT2Zmc2V0TWV0aG9kIjoibm9uZSJ9LCJjbGVhciI6eyJzb3VyY2VJbmZvIjpbXSwicGNPZmZzZXRNZXRob2QiOiJub25lIn19LCJzb3VyY2UiOnsiYXBwcm92YWwiOiJJM0J5WVdkdFlTQjJaWEp6YVc5dUlERXhDaU53Y21GbmJXRWdkSGx3WlhSeVlXTnJJR1poYkhObENnb3ZMeUJoYkdkdmNIa3VZWEpqTkM1QlVrTTBRMjl1ZEhKaFkzUXVZWEJ3Y205MllXeGZjSEp2WjNKaGJTZ3BJQzArSUhWcGJuUTJORG9LYldGcGJqb0tJQ0FnSUdsdWRHTmliRzlqYXlBNElEQWdNeklnTXdvZ0lDQWdZbmwwWldOaWJHOWpheUF3ZUFvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNOc2FXNW5jMmh2ZEM5dGIyTnJYMkpsWVdOdmJpNXdlVG95TXdvZ0lDQWdMeThnWTJ4aGMzTWdUVzlqYTBKbFlXTnZiaWhCVWtNMFEyOXVkSEpoWTNRc0lITjBZWFJsWDNSdmRHRnNjejFUZEdGMFpWUnZkR0ZzY3lobmJHOWlZV3hmWW5sMFpYTTlOalFzSUdkc2IySmhiRjkxYVc1MGN6MHdLU2s2Q2lBZ0lDQjBlRzRnVDI1RGIyMXdiR1YwYVc5dUNpQWdJQ0FoQ2lBZ0lDQmhjM05sY25RS0lDQWdJSFI0YmlCQmNIQnNhV05oZEdsdmJrbEVDaUFnSUNCaWVpQnRZV2x1WDJOeVpXRjBaVjlPYjA5d1FEWUtJQ0FnSUhCMWMyaGllWFJsYzNNZ01IZzROVEF5WkRFM1ppQXdlRFEzWXpJd1l6SXpJQzh2SUcxbGRHaHZaQ0FpYzNWaWJXbDBLSFZwYm5RMk5DeGllWFJsVzEwcGRtOXBaQ0lzSUcxbGRHaHZaQ0FpYlhWemRGOW5aWFFvZFdsdWREWTBMR0o1ZEdWYlhTbGllWFJsVzEwaUNpQWdJQ0IwZUc1aElFRndjR3hwWTJGMGFXOXVRWEpuY3lBd0NpQWdJQ0J0WVhSamFDQnpkV0p0YVhRZ2JYVnpkRjluWlhRS0lDQWdJR1Z5Y2dvS2JXRnBibDlqY21WaGRHVmZUbTlQY0VBMk9nb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzTnNhVzVuYzJodmRDOXRiMk5yWDJKbFlXTnZiaTV3ZVRveU13b2dJQ0FnTHk4Z1kyeGhjM01nVFc5amEwSmxZV052YmloQlVrTTBRMjl1ZEhKaFkzUXNJSE4wWVhSbFgzUnZkR0ZzY3oxVGRHRjBaVlJ2ZEdGc2N5aG5iRzlpWVd4ZllubDBaWE05TmpRc0lHZHNiMkpoYkY5MWFXNTBjejB3S1NrNkNpQWdJQ0J3ZFhOb1lubDBaWE1nTUhnMFl6VmpOakZpWVNBdkx5QnRaWFJvYjJRZ0ltTnlaV0YwWlNncGRtOXBaQ0lLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREFLSUNBZ0lHMWhkR05vSUdOeVpXRjBaUW9nSUNBZ1pYSnlDZ29LTHk4Z2JXOWphMTlpWldGamIyNHVUVzlqYTBKbFlXTnZiaTVqY21WaGRHVmJjbTkxZEdsdVoxMG9LU0F0UGlCMmIybGtPZ3BqY21WaGRHVTZDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjMnhwYm1kemFHOTBMMjF2WTJ0ZlltVmhZMjl1TG5CNU9qSTJDaUFnSUNBdkx5QnZjQzVCY0hCSGJHOWlZV3d1Y0hWMEtFSjVkR1Z6S0dJaUlpa3NJRzl3TG1KNlpYSnZLRGd3S1NrS0lDQWdJSEIxYzJocGJuUWdPREFLSUNBZ0lHSjZaWEp2Q2lBZ0lDQmllWFJsWTE4d0lDOHZJREI0Q2lBZ0lDQnpkMkZ3Q2lBZ0lDQmhjSEJmWjJ4dlltRnNYM0IxZEFvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNOc2FXNW5jMmh2ZEM5dGIyTnJYMkpsWVdOdmJpNXdlVG95TkFvZ0lDQWdMeThnUUdGeVl6UXVZV0pwYldWMGFHOWtLR055WldGMFpUMGljbVZ4ZFdseVpTSXBDaUFnSUNCd2RYTm9hVzUwSURFS0lDQWdJSEpsZEhWeWJnb0tDaTh2SUcxdlkydGZZbVZoWTI5dUxrMXZZMnRDWldGamIyNHVjM1ZpYldsMFczSnZkWFJwYm1kZEtDa2dMVDRnZG05cFpEb0tjM1ZpYldsME9nb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzTnNhVzVuYzJodmRDOXRiMk5yWDJKbFlXTnZiaTV3ZVRveU9Bb2dJQ0FnTHk4Z1FHRnlZelF1WVdKcGJXVjBhRzlrQ2lBZ0lDQjBlRzVoSUVGd2NHeHBZMkYwYVc5dVFYSm5jeUF4Q2lBZ0lDQmtkWEFLSUNBZ0lHeGxiZ29nSUNBZ2FXNTBZMTh3SUM4dklEZ0tJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYVc1MllXeHBaQ0J1ZFcxaVpYSWdiMllnWW5sMFpYTWdabTl5SUdGeVl6UXVkV2x1ZERZMENpQWdJQ0JpZEc5cENpQWdJQ0JrZFhBS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURJS0lDQWdJR1IxY0FvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHVjRkSEpoWTNSZmRXbHVkREUySUM4dklHOXVJR1Z5Y205eU9pQnBiblpoYkdsa0lHRnljbUY1SUd4bGJtZDBhQ0JvWldGa1pYSUtJQ0FnSUhCMWMyaHBiblFnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JREVLSUNBZ0lHeGxiZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVrZVc1aGJXbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZytDaUFnSUNCbGVIUnlZV04wSURJZ01Bb2dJQ0FnWkhWd0NpQWdJQ0JqYjNabGNpQXlDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjMnhwYm1kemFHOTBMMjF2WTJ0ZlltVmhZMjl1TG5CNU9qTXdDaUFnSUNBdkx5QmhjM05sY25RZ1ZIaHVMbk5sYm1SbGNpQTlQU0JIYkc5aVlXd3VZM0psWVhSdmNsOWhaR1J5WlhOekxDQWliMjVzZVNCMGFHVWdZM0psWVhSdmNpQndiM04wY3lCMllXeDFaWE1pQ2lBZ0lDQjBlRzRnVTJWdVpHVnlDaUFnSUNCbmJHOWlZV3dnUTNKbFlYUnZja0ZrWkhKbGMzTUtJQ0FnSUQwOUNpQWdJQ0JoYzNObGNuUWdMeThnYjI1c2VTQjBhR1VnWTNKbFlYUnZjaUJ3YjNOMGN5QjJZV3gxWlhNS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5emJHbHVaM05vYjNRdmJXOWphMTlpWldGamIyNHVjSGs2TXpFS0lDQWdJQzh2SUdGemMyVnlkQ0J5YjNWdVpDQWxJRGdnUFQwZ01Dd2dJbkp2ZFc1a0lHMTFjM1FnWW1VZ1lTQnRkV3gwYVhCc1pTQnZaaUE0SWdvZ0lDQWdaR2xuSURFS0lDQWdJR2x1ZEdOZk1DQXZMeUE0Q2lBZ0lDQWxDaUFnSUNBaENpQWdJQ0JoYzNObGNuUWdMeThnY205MWJtUWdiWFZ6ZENCaVpTQmhJRzExYkhScGNHeGxJRzltSURnS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5emJHbHVaM05vYjNRdmJXOWphMTlpWldGamIyNHVjSGs2TXpJS0lDQWdJQzh2SUdGemMyVnlkQ0IyWVd4MVpTNXNaVzVuZEdnZ1BUMGdNeklzSUNKaElIWmhiSFZsSUdseklETXlJR0o1ZEdWeklnb2dJQ0FnYkdWdUNpQWdJQ0JwYm5Salh6SWdMeThnTXpJS0lDQWdJRDA5Q2lBZ0lDQmhjM05sY25RZ0x5OGdZU0IyWVd4MVpTQnBjeUF6TWlCaWVYUmxjd29nSUNBZ0x5OGdZMjl1ZEhKaFkzUnpMM05zYVc1bmMyaHZkQzl0YjJOclgySmxZV052Ymk1d2VUb3pNd29nSUNBZ0x5OGdiV1YwWVNBOUlHOXdMa0Z3Y0Vkc2IySmhiQzVuWlhSZllubDBaWE1vUW5sMFpYTW9ZaUlpS1NrS0lDQWdJR0o1ZEdWalh6QWdMeThnTUhnS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMENpQWdJQ0JrZFhBS0lDQWdJR052ZG1WeUlESUtJQ0FnSUM4dklHTnZiblJ5WVdOMGN5OXpiR2x1WjNOb2IzUXZiVzlqYTE5aVpXRmpiMjR1Y0hrNk16UUtJQ0FnSUM4dklHeGhjM1FnUFNCdmNDNWxlSFJ5WVdOMFgzVnBiblEyTkNodFpYUmhMQ0F3S1FvZ0lDQWdaSFZ3Q2lBZ0lDQnBiblJqWHpFZ0x5OGdNQW9nSUNBZ1pYaDBjbUZqZEY5MWFXNTBOalFLSUNBZ0lHUjFjQW9nSUNBZ1kyOTJaWElnTWdvZ0lDQWdZMjkyWlhJZ013b2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzTnNhVzVuYzJodmRDOXRiMk5yWDJKbFlXTnZiaTV3ZVRvek5Rb2dJQ0FnTHk4Z1ptbHljM1FnUFNCdmNDNWxlSFJ5WVdOMFgzVnBiblEyTkNodFpYUmhMQ0E0S1FvZ0lDQWdhVzUwWTE4d0lDOHZJRGdLSUNBZ0lHVjRkSEpoWTNSZmRXbHVkRFkwQ2lBZ0lDQmpiM1psY2lBeUNpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmMyeHBibWR6YUc5MEwyMXZZMnRmWW1WaFkyOXVMbkI1T2pNMkNpQWdJQ0F2THlCaGMzTmxjblFnY205MWJtUWdQaUJzWVhOMExDQWljbTkxYm1SeklHMTFjM1FnWjI4Z2RYQWlDaUFnSUNCa2FXY2dNUW9nSUNBZ1BBb2dJQ0FnWVhOelpYSjBJQzh2SUhKdmRXNWtjeUJ0ZFhOMElHZHZJSFZ3Q2lBZ0lDQXZMeUJqYjI1MGNtRmpkSE12YzJ4cGJtZHphRzkwTDIxdlkydGZZbVZoWTI5dUxuQjVPak00Q2lBZ0lDQXZMeUJwYm1SbGVDQTlJSEp2ZFc1a0lDOHZJRGdnSlNCVFRFOVVVd29nSUNBZ2FXNTBZMTh3SUM4dklEZ0tJQ0FnSUM4S0lDQWdJSEIxYzJocGJuUWdNVGc1Q2lBZ0lDQWxDaUFnSUNCa2RYQUtJQ0FnSUM4dklHTnZiblJ5WVdOMGN5OXpiR2x1WjNOb2IzUXZiVzlqYTE5aVpXRmpiMjR1Y0hrNk16a0tJQ0FnSUM4dklHdGxlU0E5SUc5d0xtbDBiMklvYVc1a1pYZ2dMeThnVUVWU1gwdEZXU2tLSUNBZ0lHbHVkR05mTXlBdkx5QXpDaUFnSUNBdkNpQWdJQ0JwZEc5aUNpQWdJQ0JrZFhBS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5emJHbHVaM05vYjNRdmJXOWphMTlpWldGamIyNHVjSGs2TkRBS0lDQWdJQzh2SUhOc2IzUXNJR1Y0YVhOMGN5QTlJRzl3TGtGd2NFZHNiMkpoYkM1blpYUmZaWGhmWW5sMFpYTW9SMnh2WW1Gc0xtTjFjbkpsYm5SZllYQndiR2xqWVhScGIyNWZhV1FzSUd0bGVTa0tJQ0FnSUdkc2IySmhiQ0JEZFhKeVpXNTBRWEJ3YkdsallYUnBiMjVKUkFvZ0lDQWdjM2RoY0FvZ0lDQWdZWEJ3WDJkc2IySmhiRjluWlhSZlpYZ0tJQ0FnSUM4dklHTnZiblJ5WVdOMGN5OXpiR2x1WjNOb2IzUXZiVzlqYTE5aVpXRmpiMjR1Y0hrNk5ERUtJQ0FnSUM4dklHbG1JRzV2ZENCbGVHbHpkSE02Q2lBZ0lDQmlibm9nYzNWaWJXbDBYMkZtZEdWeVgybG1YMlZzYzJWQU13b2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzTnNhVzVuYzJodmRDOXRiMk5yWDJKbFlXTnZiaTV3ZVRvME1nb2dJQ0FnTHk4Z2MyeHZkQ0E5SUc5d0xtSjZaWEp2S0RrMktRb2dJQ0FnY0hWemFHbHVkQ0E1TmdvZ0lDQWdZbnBsY204S0lDQWdJR0oxY25rZ01Rb0tjM1ZpYldsMFgyRm1kR1Z5WDJsbVgyVnNjMlZBTXpvS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5emJHbHVaM05vYjNRdmJXOWphMTlpWldGamIyNHVjSGs2TkRNS0lDQWdJQzh2SUc5d0xrRndjRWRzYjJKaGJDNXdkWFFvYTJWNUxDQnZjQzV5WlhCc1lXTmxLSE5zYjNRc0lHbHVaR1Y0SUNVZ1VFVlNYMHRGV1NBcUlETXlMQ0IyWVd4MVpTa3BDaUFnSUNCa2FXY2dNZ29nSUNBZ2FXNTBZMTh6SUM4dklETUtJQ0FnSUNVS0lDQWdJR2x1ZEdOZk1pQXZMeUF6TWdvZ0lDQWdLZ29nSUNBZ1pHbG5JREVLSUNBZ0lITjNZWEFLSUNBZ0lHUnBaeUE0Q2lBZ0lDQnlaWEJzWVdObE13b2dJQ0FnWkdsbklESUtJQ0FnSUhOM1lYQUtJQ0FnSUdGd2NGOW5iRzlpWVd4ZmNIVjBDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjMnhwYm1kemFHOTBMMjF2WTJ0ZlltVmhZMjl1TG5CNU9qUTFMVFEzQ2lBZ0lDQXZMeUFqSUd4cGEyVWdkR2hsSUhKbFlXd2dZbVZoWTI5dU9pQmhablJsY2lCaElHZGhjQ0FvWVc0Z2IzVjBZV2RsS1NCMGFHVWdhMlZ3ZENCM2FXNWtiM2NnYzNSaGNuUnpJR0ZuWVdsdUxDQnpieUJoSUhKdmRXNWtDaUFnSUNBdkx5QWpJSFJvWVhRZ2QyRnpJSE5yYVhCd1pXUWdZMkZ1SUc1bGRtVnlJR0psSUhKbFlXUUtJQ0FnSUM4dklHbG1JR1pwY25OMElEMDlJREFnYjNJZ2NtOTFibVFnSVQwZ2JHRnpkQ0FySURnNkNpQWdJQ0JrYVdjZ013b2dJQ0FnWW5vZ2MzVmliV2wwWDJsbVgySnZaSGxBTlFvZ0lDQWdaR2xuSURRS0lDQWdJR2x1ZEdOZk1DQXZMeUE0Q2lBZ0lDQXJDaUFnSUNCa2FXY2dPQW9nSUNBZ0lUMEtJQ0FnSUdKNklITjFZbTFwZEY5bGJITmxYMkp2WkhsQU5nb0tjM1ZpYldsMFgybG1YMkp2WkhsQU5Ub0tJQ0FnSUdScFp5QTNDaUFnSUNCaWRYSjVJRFFLQ25OMVltMXBkRjloWm5SbGNsOXBabDlsYkhObFFEazZDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjMnhwYm1kemFHOTBMMjF2WTJ0ZlltVmhZMjl1TG5CNU9qVXhDaUFnSUNBdkx5QnZjQzVCY0hCSGJHOWlZV3d1Y0hWMEtFSjVkR1Z6S0dJaUlpa3NJRzl3TG1sMGIySW9jbTkxYm1RcElDc2diM0F1YVhSdllpaG1hWEp6ZENrZ0t5QnZjQzVsZUhSeVlXTjBLRzFsZEdFc0lERTJMQ0EyTkNrcENpQWdJQ0JrYVdjZ053b2dJQ0FnYVhSdllnb2dJQ0FnWkdsbklEUUtJQ0FnSUdsMGIySUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ1pHbG5JRFlLSUNBZ0lHVjRkSEpoWTNRZ01UWWdOalFLSUNBZ0lHTnZibU5oZEFvZ0lDQWdZbmwwWldOZk1DQXZMeUF3ZUFvZ0lDQWdjM2RoY0FvZ0lDQWdZWEJ3WDJkc2IySmhiRjl3ZFhRS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5emJHbHVaM05vYjNRdmJXOWphMTlpWldGamIyNHVjSGs2TWpnS0lDQWdJQzh2SUVCaGNtTTBMbUZpYVcxbGRHaHZaQW9nSUNBZ2NIVnphR2x1ZENBeENpQWdJQ0J5WlhSMWNtNEtDbk4xWW0xcGRGOWxiSE5sWDJKdlpIbEFOam9LSUNBZ0lDOHZJR052Ym5SeVlXTjBjeTl6YkdsdVozTm9iM1F2Ylc5amExOWlaV0ZqYjI0dWNIazZORGtLSUNBZ0lDOHZJR1ZzYVdZZ2NtOTFibVFnTFNCbWFYSnpkQ0ErUFNBeE5URXlPZ29nSUNBZ1pHbG5JRGNLSUNBZ0lHUnBaeUEwQ2lBZ0lDQXRDaUFnSUNCd2RYTm9hVzUwSURFMU1USUtJQ0FnSUQ0OUNpQWdJQ0JpZWlCemRXSnRhWFJmWVdaMFpYSmZhV1pmWld4elpVQTVDaUFnSUNBdkx5QmpiMjUwY21GamRITXZjMnhwYm1kemFHOTBMMjF2WTJ0ZlltVmhZMjl1TG5CNU9qVXdDaUFnSUNBdkx5Qm1hWEp6ZENBOUlISnZkVzVrSUMwZ01UVXdOQW9nSUNBZ1pHbG5JRGNLSUNBZ0lIQjFjMmhwYm5RZ01UVXdOQW9nSUNBZ0xRb2dJQ0FnWW5WeWVTQTBDaUFnSUNCaUlITjFZbTFwZEY5aFpuUmxjbDlwWmw5bGJITmxRRGtLQ2dvdkx5QnRiMk5yWDJKbFlXTnZiaTVOYjJOclFtVmhZMjl1TG0xMWMzUmZaMlYwVzNKdmRYUnBibWRkS0NrZ0xUNGdkbTlwWkRvS2JYVnpkRjluWlhRNkNpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmMyeHBibWR6YUc5MEwyMXZZMnRmWW1WaFkyOXVMbkI1T2pVekNpQWdJQ0F2THlCQVlYSmpOQzVoWW1sdFpYUm9iMlFLSUNBZ0lIUjRibUVnUVhCd2JHbGpZWFJwYjI1QmNtZHpJREVLSUNBZ0lHUjFjQW9nSUNBZ2JHVnVDaUFnSUNCcGJuUmpYekFnTHk4Z09Bb2dJQ0FnUFQwS0lDQWdJR0Z6YzJWeWRDQXZMeUJwYm5aaGJHbGtJRzUxYldKbGNpQnZaaUJpZVhSbGN5Qm1iM0lnWVhKak5DNTFhVzUwTmpRS0lDQWdJR0owYjJrS0lDQWdJSFI0Ym1FZ1FYQndiR2xqWVhScGIyNUJjbWR6SURJS0lDQWdJR1IxY0FvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHVjRkSEpoWTNSZmRXbHVkREUySUM4dklHOXVJR1Z5Y205eU9pQnBiblpoYkdsa0lHRnljbUY1SUd4bGJtZDBhQ0JvWldGa1pYSUtJQ0FnSUhCMWMyaHBiblFnTWdvZ0lDQWdLd29nSUNBZ1pHbG5JREVLSUNBZ0lHeGxiZ29nSUNBZ1BUMEtJQ0FnSUdGemMyVnlkQ0F2THlCcGJuWmhiR2xrSUc1MWJXSmxjaUJ2WmlCaWVYUmxjeUJtYjNJZ1lYSmpOQzVrZVc1aGJXbGpYMkZ5Y21GNVBHRnlZelF1ZFdsdWREZytDaUFnSUNCbGVIUnlZV04wSURJZ01Bb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzTnNhVzVuYzJodmRDOXRiMk5yWDJKbFlXTnZiaTV3ZVRvMU5Rb2dJQ0FnTHk4Z2NHOXpkR1ZrSUQwZ0tISnZkVzVrSUNzZ055a2dMeThnT0NBcUlEZ0tJQ0FnSUdScFp5QXhDaUFnSUNCd2RYTm9hVzUwSURjS0lDQWdJQ3NLSUNBZ0lHbHVkR05mTUNBdkx5QTRDaUFnSUNBdkNpQWdJQ0JwYm5Salh6QWdMeThnT0FvZ0lDQWdLZ29nSUNBZ0x5OGdZMjl1ZEhKaFkzUnpMM05zYVc1bmMyaHZkQzl0YjJOclgySmxZV052Ymk1d2VUbzFOZ29nSUNBZ0x5OGdiV1YwWVNBOUlHOXdMa0Z3Y0Vkc2IySmhiQzVuWlhSZllubDBaWE1vUW5sMFpYTW9ZaUlpS1NrS0lDQWdJR0o1ZEdWalh6QWdMeThnTUhnS0lDQWdJR0Z3Y0Y5bmJHOWlZV3hmWjJWMENpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmMyeHBibWR6YUc5MEwyMXZZMnRmWW1WaFkyOXVMbkI1T2pVM0NpQWdJQ0F2THlCaGMzTmxjblFnY0c5emRHVmtJRHc5SUc5d0xtVjRkSEpoWTNSZmRXbHVkRFkwS0cxbGRHRXNJREFwTENBaWRHaGhkQ0J5YjNWdVpDQm9ZWE1nYm05MElHSmxaVzRnY0c5emRHVmtJSGxsZENJS0lDQWdJR1IxY0FvZ0lDQWdhVzUwWTE4eElDOHZJREFLSUNBZ0lHVjRkSEpoWTNSZmRXbHVkRFkwQ2lBZ0lDQmthV2NnTWdvZ0lDQWdQajBLSUNBZ0lHRnpjMlZ5ZENBdkx5QjBhR0YwSUhKdmRXNWtJR2hoY3lCdWIzUWdZbVZsYmlCd2IzTjBaV1FnZVdWMENpQWdJQ0F2THlCamIyNTBjbUZqZEhNdmMyeHBibWR6YUc5MEwyMXZZMnRmWW1WaFkyOXVMbkI1T2pVNENpQWdJQ0F2THlCaGMzTmxjblFnY0c5emRHVmtJRDQ5SUc5d0xtVjRkSEpoWTNSZmRXbHVkRFkwS0cxbGRHRXNJRGdwTENBaWRHaGhkQ0J5YjNWdVpDQnBjeUJ1YnlCc2IyNW5aWElnYTJWd2RDSUtJQ0FnSUdsdWRHTmZNQ0F2THlBNENpQWdJQ0JsZUhSeVlXTjBYM1ZwYm5RMk5Bb2dJQ0FnWkdsbklERUtJQ0FnSUR3OUNpQWdJQ0JoYzNObGNuUWdMeThnZEdoaGRDQnliM1Z1WkNCcGN5QnVieUJzYjI1blpYSWdhMlZ3ZEFvZ0lDQWdMeThnWTI5dWRISmhZM1J6TDNOc2FXNW5jMmh2ZEM5dGIyTnJYMkpsWVdOdmJpNXdlVG8xT1FvZ0lDQWdMeThnYVc1a1pYZ2dQU0J3YjNOMFpXUWdMeThnT0NBbElGTk1UMVJUQ2lBZ0lDQnBiblJqWHpBZ0x5OGdPQW9nSUNBZ0x3b2dJQ0FnY0hWemFHbHVkQ0F4T0RrS0lDQWdJQ1VLSUNBZ0lDOHZJR052Ym5SeVlXTjBjeTl6YkdsdVozTm9iM1F2Ylc5amExOWlaV0ZqYjI0dWNIazZOakFLSUNBZ0lDOHZJSE5zYjNRZ1BTQnZjQzVCY0hCSGJHOWlZV3d1WjJWMFgySjVkR1Z6S0c5d0xtbDBiMklvYVc1a1pYZ2dMeThnVUVWU1gwdEZXU2twQ2lBZ0lDQmtkWEFLSUNBZ0lHbHVkR05mTXlBdkx5QXpDaUFnSUNBdkNpQWdJQ0JwZEc5aUNpQWdJQ0JoY0hCZloyeHZZbUZzWDJkbGRBb2dJQ0FnTHk4Z1kyOXVkSEpoWTNSekwzTnNhVzVuYzJodmRDOXRiMk5yWDJKbFlXTnZiaTV3ZVRvMk1Rb2dJQ0FnTHk4Z2NtVjBkWEp1SUc5d0xuTm9ZVE5mTWpVMktHOXdMbVY0ZEhKaFkzUW9jMnh2ZEN3Z2FXNWtaWGdnSlNCUVJWSmZTMFZaSUNvZ016SXNJRE15S1NBcklHOXdMbWwwYjJJb2NtOTFibVFwSUNzZ2RYTmxjbDlrWVhSaEtRb2dJQ0FnYzNkaGNBb2dJQ0FnYVc1MFkxOHpJQzh2SURNS0lDQWdJQ1VLSUNBZ0lHbHVkR05mTWlBdkx5QXpNZ29nSUNBZ0tnb2dJQ0FnYVc1MFkxOHlJQzh2SURNeUNpQWdJQ0JsZUhSeVlXTjBNd29nSUNBZ2RXNWpiM1psY2lBeUNpQWdJQ0JwZEc5aUNpQWdJQ0JqYjI1allYUUtJQ0FnSUhOM1lYQUtJQ0FnSUdOdmJtTmhkQW9nSUNBZ2MyaGhNMTh5TlRZS0lDQWdJQzh2SUdOdmJuUnlZV04wY3k5emJHbHVaM05vYjNRdmJXOWphMTlpWldGamIyNHVjSGs2TlRNS0lDQWdJQzh2SUVCaGNtTTBMbUZpYVcxbGRHaHZaQW9nSUNBZ2NIVnphR0o1ZEdWeklEQjRNVFV4Wmpkak56VXdNREl3Q2lBZ0lDQnpkMkZ3Q2lBZ0lDQmpiMjVqWVhRS0lDQWdJR3h2WndvZ0lDQWdjSFZ6YUdsdWRDQXhDaUFnSUNCeVpYUjFjbTRLIiwiY2xlYXIiOiJJM0J5WVdkdFlTQjJaWEp6YVc5dUlERXhDaU53Y21GbmJXRWdkSGx3WlhSeVlXTnJJR1poYkhObENnb3ZMeUJoYkdkdmNIa3VZWEpqTkM1QlVrTTBRMjl1ZEhKaFkzUXVZMnhsWVhKZmMzUmhkR1ZmY0hKdlozSmhiU2dwSUMwK0lIVnBiblEyTkRvS2JXRnBiam9LSUNBZ0lIQjFjMmhwYm5RZ01Rb2dJQ0FnY21WMGRYSnVDZz09In0sImJ5dGVDb2RlIjp7ImFwcHJvdmFsIjoiQ3lBRUNBQWdBeVlCQURFWkZFUXhHRUVBRm9JQ0JJVUMwWDhFUjhJTUl6WWFBSTRDQUJnQXZ3Q0FCRXhjWWJvMkdnQ09BUUFCQUlGUXJ5aE1aNEVCUXpZYUFVa1ZJaEpFRjBrMkdnSkpJMW1CQWdoTEFSVVNSRmNDQUVsT0FqRUFNZ2tTUkVzQkloZ1VSQlVrRWtRb1pFbE9Ba2tqVzBsT0FrNERJbHRPQWtzQkRFUWlDb0c5QVJoSkpRb1dTVElJVEdWQUFBV0JZSzlGQVVzQ0pSZ2tDMHNCVEVzSVhVc0NUR2RMQTBFQUNrc0VJZ2hMQ0JOQkFCZExCMFVFU3djV1N3UVdVRXNHVnhCQVVDaE1aNEVCUTBzSFN3UUpnZWdMRDBILzRVc0hnZUFMQ1VVRVF2L1dOaG9CU1JVaUVrUVhOaG9DU1NOWmdRSUlTd0VWRWtSWEFnQkxBWUVIQ0NJS0lnc29aRWtqVzBzQ0QwUWlXMHNCRGtRaUNvRzlBUmhKSlFvV1pFd2xHQ1FMSkZoUEFoWlFURkNZZ0FZVkgzeDFBQ0JNVUxDQkFVTT0iLCJjbGVhciI6IkM0RUJRdz09In0sImNvbXBpbGVySW5mbyI6eyJjb21waWxlciI6InB1eWEiLCJjb21waWxlclZlcnNpb24iOnsibWFqb3IiOjUsIm1pbm9yIjo3LCJwYXRjaCI6MSwiY29tbWl0SGFzaCI6bnVsbH19LCJldmVudHMiOltdLCJ0ZW1wbGF0ZVZhcmlhYmxlcyI6e30sInNjcmF0Y2hWYXJpYWJsZXMiOnt9fQ==";
    }

}

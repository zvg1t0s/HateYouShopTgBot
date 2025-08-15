using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HateYouShopTgBot
{
    internal class Order
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public int ItemId { get; set; }
        
        public string DileveryType { get; set; } = string.Empty;
        public string OrderSize { get; set; } = string.Empty;

        public string OrderAdress { get; set; } = string.Empty;

        public string PaymentType { get; set; } = string.Empty;
        


    }
}

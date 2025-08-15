using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HateYouShopTgBot
{
    public class Item
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int Type { get; set; }
        public   string Name { get;set; }
        public   string Description { get; set; }
        public   string Size { get;set; }
        
        public string Price { get; set; }
        public   string imageUrl { get; set; }


    }
    
}

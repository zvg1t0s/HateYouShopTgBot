using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HateYouShopTgBot
{
    internal class Operations
    {
        public static string CreateItemType(ItemType type)
        {
            using (ShopContext db = new ShopContext())
            {
                db.itemTypes.Add(type);
                db.SaveChanges();
                return $"Раздел {type.Name} успешно создан.";
            }
        }
        public static IEnumerable<ItemType> ReadItemType(){
            using (ShopContext db = new ShopContext())
            {
                return db.itemTypes.ToList();
            }        
        }
        public static ItemType ReadItemType(int typeid)
        {
            using( ShopContext db = new ShopContext())
            {
                if (typeid != null)
                {
                    return db.itemTypes.Find(typeid);
                }
                else return new ItemType();
                
            }
        }
        public static void UpdateItemType(ItemType type)
        {
            using(ShopContext db = new ShopContext())
            {
                db.itemTypes.Update(type);
                db.SaveChanges();
            }
        }
        public static string DeleteItemType(ItemType type)
        {
            using(ShopContext db = new ShopContext())
            {
                
                db.itemTypes.Remove(type);
                db.SaveChanges();
                return "Раздел успешно удален.";
            }
        }
        public static string CreateItem(Item item)
        {
            using(ShopContext db = new ShopContext())
            {
                db.Items.Add(item);
                db.SaveChanges();
                return "Товар успешно создан.";
            }
        }
        public static Item ReadItem(Item item)
        {
            using (ShopContext db = new ShopContext())
            {
               return db.Items.Find(item);
            }
        }
        public static IEnumerable<Item> ReadItem()
        {
            using (ShopContext db = new ShopContext())
            {
                return db.Items.ToList();
            }
        }
        public static void UpdateItem(Item item)
        {
            using (ShopContext db = new ShopContext())
            {
                db.Items.Update(item);
                db.SaveChanges();
            }

        }
        public static string DeleteItem(Item item)
        {
            using (ShopContext db = new ShopContext())
            {
                db.Items.Remove(item);
                return "Товар успешно удален.";
            }
        }
        public static string DeleteItem(int itemId)
        {
            using (ShopContext db = new ShopContext())
            {
                Item item = db.Items.Find(itemId);
                File.Delete(item.imageUrl);
                db.Items.Remove(item);
                db.SaveChanges();
                return "Товар успешно удален.";
            }
        }
        public static string CreateOrder(Order order)
        {
            using(ShopContext db = new ShopContext())
            {
                db.orders.Add(order);
                db.SaveChanges();
                return "Заказ оформлен.";
            }
        }
        public static Order OrderRead(Order order){
            using (ShopContext db = new ShopContext())
            {
                return  db.orders.Find(order);
               
            }
            
        }
        public static string OrderUpdate(Order order)
        {
            using (ShopContext db = new ShopContext())
            {
                db.orders.Update(order);
                db.SaveChanges();
                return "Вы изменили детали заказа.";
            }
        }
        public static string OrderDelete(Order order)
        {
            using (ShopContext db = new ShopContext())
            {
                db.orders.Remove(order);
                db.SaveChanges();
                return "Заказ удален из списка.";
            }
        }
    }
}

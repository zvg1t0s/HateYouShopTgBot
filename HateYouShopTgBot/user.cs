using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HateYouShopTgBot
{
    internal class user
    {
        public long id;
        
        public State state = State.None;
        public Item item = new Item();
        public ItemType itemType;
        public int lastMessageId = 0;
        public List<int> itemsMessageIds = new List<int>();
        public Order order = new Order();
        public user(long id, State s)
        {
            this.id = id;
            
            this.state = s;
        }

        public static List<user> users = new List<user>();
        public enum State
        {
            None,
            WaitingForNewItemType,
            WaitingForItemTypeEditSelect,
            WaitingForItemTypeEditName,
            WaitingForItemTypeDelete,
            WaitingForNewItemName,
            WaitingForNewItemDesc,
            WaitingForNewItemPhoto,
            WaitingForNewItemSizes,
            WaitingForNewItemPrice,
            WaitingForNewItemCategory,
            WaitingForNewItemAccept,
            WaitingForItemToDelete,
            WaitingForConcreteItemDelete,
            WaitingForItemToEdit,
            WaitingForConcreteItemEdit,
            WaitingForNone,
            ClientSelectedCategory,
            ClientSelectedSize,
            ClientSelected,
            ClientSelectedDileveryType,
            ClientSelectedAdress,
            ClientConfirmingAdress,
            ClientConfirmedAdress,
            

        }
    }
}

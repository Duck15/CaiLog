using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Tile_Entities;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using CaiLog;

namespace Platform
{
    [ApiVersion(2, 1)]
    public class Platform : TerrariaPlugin
    {

        public override string Author => "Cai (物品来自GK) & 2409升级适配";

        public override string Description => "详细的 数据包日志记录";

        public override string Name => "CaiLog";

        public override Version Version => new(2026, 2, 25, 0);

        public Platform(Main game)
        : base(game)
        {
        }
        public override void Initialize()
        {
            ServerApi.Hooks.NetGetData.Register(this, GetData);
            ServerApi.Hooks.GamePostUpdate.Register(this, GamePostUpdate);
        }


        private int _count;
        private void GamePostUpdate(EventArgs args)
        {
            if (_count == 3600)
            {
                Logger.Write();
                _count = 0;
            }
            _count++;
        }

        private static readonly List<int> Projectiles = new() { 621, 28, 519, 516, 637, 29, 108, 69, 37, 470, 339, 341, 70, 463, 11, 773, 910, 911, 780, 799, 784, 787, 790, 797, 796, 806, 807, 808, 810, 809, 906, 905, 904, 903, 102, 108 };
        private static void GetData(GetDataEventArgs args)
        {
            if (args.Handled)
            {
                return;
            }
            TSPlayer tSPlayer = TShock.Players[args.Msg.whoAmI];
            if (tSPlayer is not { ConnectionAlive: true } || !tSPlayer.Active)
            {
                return;
            }
            switch (args.MsgID)
            {
                case PacketTypes.PlayerSlot:
                    using (BinaryReader binaryReader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length)))
                    {
                        binaryReader.ReadByte();
                        short num = binaryReader.ReadInt16();
                        short num2 = binaryReader.ReadInt16();
                        byte prefixWeWant = binaryReader.ReadByte();
                        short type = binaryReader.ReadInt16();
                        Item item = new();
                        item.netDefaults(type);
                        item.Prefix(prefixWeWant);
                        if (num >= 0 && num <= NetItem.MaxInventory)
                        {
                            if (num < 58)
                            {
                                if ((tSPlayer.TPlayer.inventory[num].type != item.type || num2 != tSPlayer.TPlayer.inventory[num].stack) && (tSPlayer.TPlayer.inventory[num].type != item.type))
                                {

                                    Logger.Log("{0}({8},{9})修改背包第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.inventory[num].Name, tSPlayer.TPlayer.inventory[num].type, tSPlayer.TPlayer.inventory[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                }
                            }
                            else
                            {
                                switch (num)
                                {
                                    case 58:
                                        if (tSPlayer.TPlayer.inventory[num].type != item.type || num2 != tSPlayer.TPlayer.inventory[num].stack)
                                        {
                                            Logger.Log("{0}({7},{8})手持由{1}({2})×{3}变为{4}({5})×{6}", args.MsgID, tSPlayer.Name, tSPlayer.TPlayer.inventory[num].Name, tSPlayer.TPlayer.inventory[num].type, tSPlayer.TPlayer.inventory[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                            if (item.type != 0)
                                            {
                                                Logger.Log("{0}({4},{5})拿起手持{1}({2})×{3}", args.MsgID, tSPlayer.Name, item.Name, item.type, item.stack, tSPlayer.TileX, tSPlayer.TileY);
                                            }
                                            if (item.type == 0)
                                            {
                                                Logger.Log("{0}({4},{5})放下手持{1}({2})×{3}", args.MsgID, tSPlayer.Name, tSPlayer.TPlayer.inventory[num].Name, tSPlayer.TPlayer.inventory[num].type, tSPlayer.TPlayer.inventory[num].stack, tSPlayer.TileX, tSPlayer.TileY);
                                            }
                                        }
                                        break;
                                    case 59:
                                    case 60:
                                    case 61:
                                    case 62:
                                    case 63:
                                    case 64:
                                    case 65:
                                    case 66:
                                    case 67:
                                    case 68:
                                    case 69:
                                    case 70:
                                    case 71:
                                    case 72:
                                    case 73:
                                    case 74:
                                    case 75:
                                    case 76:
                                    case 77:
                                    case 78:
                                        num = (short)(num - 59);
                                        if ((tSPlayer.TPlayer.armor[num].type != item.type || num2 != tSPlayer.TPlayer.armor[num].stack) && (tSPlayer.TPlayer.armor[num].type != item.type))
                                        {
                                            Logger.Log("{0}({8},{9})修改装备第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.armor[num].Name, tSPlayer.TPlayer.armor[num].type, tSPlayer.TPlayer.armor[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                        }
                                        break;
                                    default:
                                        if (num <= 88)
                                        {
                                            num = (short)(num - 79);
                                            if ((tSPlayer.TPlayer.dye[num].type != item.type || num2 != tSPlayer.TPlayer.dye[num].stack) && (tSPlayer.TPlayer.dye[num].type != item.type))
                                            {
                                                Logger.Log("{0}({8},{9})修改染料第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.dye[num].Name, tSPlayer.TPlayer.dye[num].type, tSPlayer.TPlayer.dye[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                            }

                                        }
                                        else if (num <= 93)
                                        {
                                            num = (short)(num - 89);
                                            if ((tSPlayer.TPlayer.miscEquips[num].type != item.type || num2 != tSPlayer.TPlayer.miscEquips[num].stack) && (tSPlayer.TPlayer.miscEquips[num].type != item.type))
                                            {
                                                Logger.Log("{0}({8},{9})修改时装第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.miscEquips[num].Name, tSPlayer.TPlayer.miscEquips[num].type, tSPlayer.TPlayer.miscEquips[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                            }
                                        }

                                        else if (num <= 98)
                                        {

                                            num = (short)(num - 94);
                                            if ((tSPlayer.TPlayer.miscDyes[num].type != item.type || num2 != tSPlayer.TPlayer.miscDyes[num].stack) && (tSPlayer.TPlayer.miscDyes[num].type != item.type))
                                            {
                                                Logger.Log("{0}({8},{9})修改的时装染料第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.miscDyes[num].Name, tSPlayer.TPlayer.miscDyes[num].type, tSPlayer.TPlayer.miscDyes[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                            }
                                        }

                                        else if (num <= 138)
                                        {
                                            num = (short)(num - 99);
                                            if (tSPlayer.TPlayer.bank.item[num].type != item.type || num2 != tSPlayer.TPlayer.bank.item[num].stack)
                                            {
                                                Logger.Log("{0}({8},{9})修改猪罐第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.bank.item[num].Name, tSPlayer.TPlayer.bank.item[num].type, tSPlayer.TPlayer.bank.item[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                            }
                                        }
                                        else if (num <= 178)
                                        {
                                            num = (short)(num - 139);
                                            if (tSPlayer.TPlayer.bank2.item[num].type != item.type || num2 != tSPlayer.TPlayer.bank2.item[num].stack)
                                            {
                                                Logger.Log("{0}({8},{9})修改保险箱第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.bank2.item[num].Name, tSPlayer.TPlayer.bank2.item[num].type, tSPlayer.TPlayer.bank2.item[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                            }
                                        }
                                        else
                                        {
                                            switch (num)
                                            {
                                                case 179:
                                                    Logger.Log("{0}({7},{8})修改垃圾桶{1}({2})×{3}为{4}({5})×{6}", args.MsgID, tSPlayer.Name, tSPlayer.TPlayer.trashItem.Name, tSPlayer.TPlayer.trashItem.type, tSPlayer.TPlayer.trashItem.stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                                    break;
                                                case 180:
                                                case 181:
                                                case 182:
                                                case 183:
                                                case 184:
                                                case 185:
                                                case 186:
                                                case 187:
                                                case 188:
                                                case 189:
                                                case 190:
                                                case 191:
                                                case 192:
                                                case 193:
                                                case 194:
                                                case 195:
                                                case 196:
                                                case 197:
                                                case 198:
                                                case 199:
                                                case 200:
                                                case 201:
                                                case 202:
                                                case 203:
                                                case 204:
                                                case 205:
                                                case 206:
                                                case 207:
                                                case 208:
                                                case 209:
                                                case 210:
                                                case 211:
                                                case 212:
                                                case 213:
                                                case 214:
                                                case 215:
                                                case 216:
                                                case 217:
                                                case 218:
                                                case 219:
                                                    num = (short)(num - 180);
                                                    if (tSPlayer.TPlayer.bank3.item[num].type != item.type || num2 != tSPlayer.TPlayer.bank3.item[num].stack)
                                                    {
                                                        Logger.Log("{0}({8},{9})修改护卫熔炉第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.bank3.item[num].Name, tSPlayer.TPlayer.bank3.item[num].type, tSPlayer.TPlayer.bank3.item[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                                    }
                                                    break;
                                                default:
                                                    try
                                                    {
                                                        num = (short)(num - 220);
                                                        if (tSPlayer.TPlayer.bank4.item[num].type != item.type || num2 != tSPlayer.TPlayer.bank4.item[num].stack)
                                                        {
                                                            Logger.Log("{0}({8},{9})修改虚空袋第{1}格{2}({3})×{4}为{5}({6})×{7}", args.MsgID, tSPlayer.Name, num, tSPlayer.TPlayer.bank4.item[num].Name, tSPlayer.TPlayer.bank4.item[num].type, tSPlayer.TPlayer.bank4.item[num].stack, item.Name, item.type, num2, tSPlayer.TileX, tSPlayer.TileY);
                                                        }
                                                        break;
                                                    }
                                                    catch
                                                    {
                                                        // ignored
                                                    }

                                                    break;
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        return;
                    }
                case PacketTypes.CompleteAnglerQuest:
                    {
                        Logger.Log("{0}({1},{2})完成了今日渔夫任务", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY);
                        break;
                    }
                case PacketTypes.TogglePvp:
                {
                    using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                    _ = reader.ReadByte();
                    bool flag11 = reader.ReadBoolean();
                    Logger.Log("{0}({2},{3}){1}了PVP模式!", args.MsgID, tSPlayer.Name, flag11 ? "打开" : "关闭", tSPlayer.TileX, tSPlayer.TileY);
                    break;
                }
                case PacketTypes.PlayerTeam:
                {
                    using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                    _ = reader.ReadByte();
                    int num127 = reader.ReadByte();
                    string teamName = num127 switch //无队伍0，红队1，绿队2，蓝队3，黄队4，粉队5
                    {
                        0 => "无",
                        1 => "红",
                        2 => "绿",
                        3 => "蓝",
                        4 => "黄",
                        5 => "粉",
                        _ => "异常"
                    };
                    Logger.Log("{0}({2},{3})加入了{1}队伍", args.MsgID, tSPlayer.Name, teamName, tSPlayer.TileX, tSPlayer.TileY);
                    break;
                }

                case PacketTypes.SyncLoadout:
                {
                    using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                    _ = reader.ReadByte();
                    int num4 = reader.ReadByte();
                    Logger.Log("{0}({2},{3})切换到装备栏{1}", args.MsgID, tSPlayer.Name, num4 + 1, tSPlayer.TileX, tSPlayer.TileY);

                    break;
                }
                case PacketTypes.Teleport:
                    {
                        using (BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length)))
                        {
                            BitsByte bitsByte7 = reader.ReadByte();
                            int num49 = reader.ReadInt16();
                            Vector2 vector = reader.ReadVector2();
                            _ = reader.ReadByte();
                            int num51 = 0;
                            if (bitsByte7[0])
                            {
                                num51++;
                            }

                            if (bitsByte7[1])
                            {
                                num51 += 2;
                            }

                            bool flag5 = bitsByte7[2];
                            
                            if (bitsByte7[3])
                            {
                                _ = reader.ReadInt32();
                            }

                            if (flag5)
                            {
                                vector = Main.player[num49].position;
                            }
                            switch (num51)
                            {
                                case 0:
                                    Logger.Log("{0}将在({1},{2})进行传送", args.MsgID, tSPlayer.Name, (int)vector.X / 16, (int)vector.Y / 16);
                                    break;
                                case 1:
                                    Logger.Log("{0}将对{1}({2})进行传送", args.MsgID, tSPlayer.Name, Main.npc[num49].FullName, Main.npc[num49].type);
                                    break;
                                case 2:
                                {

                                    Logger.Log("{0}将在({1},{2})进行传送", args.MsgID, tSPlayer.Name, (int)vector.X / 16, (int)vector.Y / 16);
                                    break;
                                }

                            }
                            break;
                        }
                    }
                case PacketTypes.NpcTalk:
                    {
                        using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        int num2 = reader.ReadByte();

                        int npcIndex = reader.ReadInt16();
                        if (npcIndex == -1)
                        {
                            return;
                        }
                        if (Main.npc[npcIndex] != null)
                        {
                            Logger.Log("{0}({2},{3})正在与{1}对话", args.MsgID, tSPlayer.Name, Main.npc[npcIndex].FullName, tSPlayer.TileX, tSPlayer.TileY);
                        }

                        break;
                    }
                case PacketTypes.PlayerDeathV2:
                    {
                        using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        int num231 = reader.ReadByte();
                        PlayerDeathReason playerDeathReason = PlayerDeathReason.FromReader(reader);
                        int num232 = reader.ReadInt16();
                        int num233 = reader.ReadByte() - 1;
                        bool pvp = ((BitsByte)reader.ReadByte())[0];
                        Logger.Log("{0}{4}在({1},{2})死亡，死亡信息是:{3}", args.MsgID, tSPlayer.Name, (int)tSPlayer.X / 16, (int)tSPlayer.Y / 16, playerDeathReason.GetDeathText(tSPlayer.Name), pvp ? "(PVP)" : "");
                        break;
                    }
                case PacketTypes.ChestUnlock:
                    {
                        using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        int num147 = reader.ReadByte();
                        int num148 = reader.ReadInt16();
                        int num149 = reader.ReadInt16();
                        switch (num147)
                        {
                            case 1:
                                Logger.Log("{0}解锁了一个位于({1},{2})的箱子", args.MsgID, tSPlayer.Name, num148, num149);
                                break;
                            case 2:
                                Logger.Log("{0}解锁了一个位于({1},{2})的神庙大门", args.MsgID, tSPlayer.Name, num148, num149);
                                break;
                            case 3:
                                Logger.Log("{0}锁定了一个位于({1},{2})的箱子", args.MsgID, tSPlayer.Name, num148, num149);
                                break;
                        }

                        break;
                    }
                case PacketTypes.ChestOpen:
                {
                    using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                    int num258 = reader.ReadInt16();
                    int num259 = reader.ReadInt16();
                    int num260 = reader.ReadInt16();
                    int num261 = reader.ReadByte();
                    string name2 = string.Empty;
                    if (num261 != 0)
                    {
                        if (num261 <= 20)
                        {
                            name2 = reader.ReadString();
                        }
                    }
                    if (name2 == "")
                    {
                        return;
                    }
                    int chest3 = Main.player[tSPlayer.Index].chest;
                    Logger.Log("{0}将箱子{1}({2},{3})重命名为{4}", args.MsgID, tSPlayer.Name, chest3, Main.chest[chest3].x, Main.chest[chest3].y, name2);
                    break;
                }
                case PacketTypes.ToggleParty:
                    {

                        using (BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length)))
                        {

                            Logger.Log("{0}({2},{3}){1}了派对事件", args.MsgID, tSPlayer.Name, !BirthdayParty.ManualParty ? "开始" : "结束", tSPlayer.TileX, tSPlayer.TileY);
                            break;
                        }
                    }
                //case PacketTypes.ForceItemIntoNearestChest: //？？？？？？？？？？？？？？
                //    {
                //        using (BinaryReader reader = new BinaryReader(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length)))
                //        {

                //            Loger.Log("{0}尝试将物品快速堆叠进箱子", tSPlayer.Name);
                //            break;
                //        }
                //    }
                case PacketTypes.NpcStrike:
                {
                    using BinaryReader binaryReader2 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                    short num4 = binaryReader2.ReadInt16();
                    short num5 = binaryReader2.ReadInt16();
                    if (Main.npc[num4] != null)
                    {
                        if (num5 > 10000)
                        {
                            Logger.Log("{0}({3},{4})对{2}造成异常伤害{1}", args.MsgID, tSPlayer.Name, num5, Main.npc[num4].FullName, tSPlayer.TileX, tSPlayer.TileY);

                        }
                    }
                    return;
                }////？
                case PacketTypes.SyncItemCannotBeTakenByEnemies:
                case PacketTypes.UpdateItemDrop:
                case PacketTypes.SyncItemsWithShimmer:
                case PacketTypes.ItemDrop:
                {
                    using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
        
                    int b = (int)args.MsgID;
                    int num121 = reader.ReadInt16();
                    Vector2 vec = reader.ReadVector2();
                    Vector2 velocity3 = reader.ReadVector2();
                    int stack5 = reader.ReadInt16();
                    int prefixWeWant3 = reader.ReadByte();
                    _ = reader.ReadByte();
                    int num123 = reader.ReadInt16();
                    int timeLeftInWhichTheItemCannotBeTakenByEnemies = 0;
                    switch (b)
                    {
                        case 145:
                            _ = reader.ReadBoolean();
                            _ = reader.ReadSingle();
                            break;
                        case 148:
                            timeLeftInWhichTheItemCannotBeTakenByEnemies = reader.ReadByte();
                            break;
                    }

                    if (Main.timeItemSlotCannotBeReusedFor[num121] > 0)
                    {
                        break;
                    }

                    if (num123 == 0)
                    {
                        break;
                    }

                    if (num121 == 400)
                    {
                        Item item3 = new();
                        item3.netDefaults(num123);
                        //num121 = Item.NewItem(new EntitySource_Sync(), (int)position3.X, (int)position3.Y, item3.width, item3.height, item3.type, stack5, noBroadcast: true);
                    }

                    Item item4 = new();
                    WorldItem worldItem = new(); // reLogic最新出品：震撼美味！Poooo如是说道
                    item4.netDefaults(num123);
                    item4.Prefix(prefixWeWant3);
                    item4.stack = stack5;
                    worldItem.velocity = velocity3;
                    // item4.active更新为只读参数了 只能get到 不能set了
                    worldItem.playerIndexTheItemIsReservedFor = Main.myPlayer;
                    worldItem.timeLeftInWhichTheItemCannotBeTakenByEnemies =
                        timeLeftInWhichTheItemCannotBeTakenByEnemies;
                    Logger.Log("{0}坐标({1},{2})在({3},{4})掉落物品{5}({6})×{7}", args.MsgID, tSPlayer.Name,
                        tSPlayer.TileX, tSPlayer.TileY, vec.ToTileCoordinates().X, vec.ToTileCoordinates().Y,
                        item4.Name, item4.type, item4.stack);
                    break;
                    
                }
                case PacketTypes.ChestItem:
                    {

                        using BinaryReader binaryReader4 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        short num10 = binaryReader4.ReadInt16();
                        byte b = binaryReader4.ReadByte();
                        short num11 = binaryReader4.ReadInt16();
                        binaryReader4.ReadByte();
                        short type2 = binaryReader4.ReadInt16();
                        Item item3 = new();
                        item3.netDefaults(type2);
                        if (Main.chest[num10].item[b].type != item3.type || num11 != Main.chest[num10].item[b].stack)
                        {
                            Logger.Log("{0}修改箱子({1},{2})第{3}格{4}({5})×{6}为{7}({8})×{9}", args.MsgID, tSPlayer.Name, Main.chest[num10].x, Main.chest[num10].y, b + 1, Main.chest[num10].item[b].Name, Main.chest[num10].item[b].type, Main.chest[num10].item[b].stack, item3.Name, item3.type, num11);
                        }
                        return;
                    }
                //case PacketTypes.PlayerUpdate: // 这串呗cai注释成滚木了 我感觉是追踪物品？玩家物品使用 
                // // 不过挂钩了PlayerUpdate 有点奇奇怪怪 我不知道这是读哪个包 如果是13号，，那很吃性能了
                //    {
                //        using (BinaryReader binaryReader5 = new BinaryReader(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length)))
                //        {
                //            binaryReader5.ReadByte();
                //            ControlSet controlSet = new ControlSet(binaryReader5.ReadByte());
                //            new MiscDataSet1(binaryReader5.ReadByte());
                //            new MiscDataSet2(binaryReader5.ReadByte());
                //            new MiscDataSet3(binaryReader5.ReadByte());
                //            byte b2 = binaryReader5.ReadByte();
                //            binaryReader5.ReadVector2();
                //            Item item4 = new Item();
                //            item4.netDefaults(tSPlayer.TPlayer.inventory[b2].type);
                //            if (item4 != null && item4.type != 0 && controlSet.IsUsingItem)
                //            {
                //                string name = tSPlayer.TPlayer.inventory[b2].Name;
                //                foreach (string text in 追踪物品表)
                //                {
                //                    if (name == text || tSPlayer.TPlayer.inventory[b2].type.ToString() == text)
                //                    {
                //                        Loger.Log("{0} 使用了 {1} ({2}) 在 ({3},{4})", tSPlayer.Name, name, tSPlayer.TPlayer.inventory[b2].type, tSPlayer.TileX, tSPlayer.TileY);
                //                        break;
                //                    }
                //                }
                //            }
                //            return;
                //        }
                //    }
                case PacketTypes.ProjectileNew:
                    {
                        using BinaryReader binaryReader6 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        binaryReader6.ReadInt16();
                        binaryReader6.ReadVector2();
                        binaryReader6.ReadVector2();
                        binaryReader6.ReadByte();
                        short num12 = binaryReader6.ReadInt16();
                        if (Projectiles.Contains(num12))
                        {
                            Logger.Log("{0}发射了{4}({1})在({2},{3})", args.MsgID, tSPlayer.Name, num12, tSPlayer.TileX, tSPlayer.TileY, Lang.GetProjectileName(num12));
                        }

                        return;
                    }
                case PacketTypes.NpcSpecial:
                {
                    using BinaryReader reader = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                    _ = reader.ReadByte();
                    byte b11 = reader.ReadByte();
                    switch (b11)
                    {
                        case 1:
                            Logger.Log("{0}({1},{2})召唤了骷髅王", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY);
                            //NPC.SpawnSkeletron(b10);
                            //骷髅王
                            break;
                        case 3:
                            Logger.Log("{0}({1},{2})使用了附魔日晷", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY);
                            //日冕
                            break;
                        case 5:
                            //火把神
                            Logger.Log("{0}({1},{2})召唤了火炬神", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY);
                            break;
                        case 6:
                            //月
                            Logger.Log("{0}({1},{2})使用了附魔月晷", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY);
                            break;
                    }

                    break;
                }

                case PacketTypes.ProjectileDestroy:
                {
                    using BinaryReader binaryReader7 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                    short num14 = binaryReader7.ReadInt16();
                    byte b3 = binaryReader7.ReadByte();
                    b3 = (byte)tSPlayer.Index;
                    int num15 = 0;
                    string text2 = "";
                    int num16 = 0;
                    int num17 = 0;
                    for (int j = 0; j < 1000; j++)
                    {
                        if (Main.projectile[j].identity != num14 || Main.projectile[j].owner != b3) continue;
                        num15 = Main.projectile[j].type;
                        text2 = Main.projectile[j].Name;
                        num16 = (int)Main.projectile[j].oldPosition.X / 16;
                        num17 = (int)Main.projectile[j].oldPosition.Y / 16;
                        break;
                    }
                    if (Projectiles.Contains(num15))
                    {
                        Logger.Log("{0}({1},{2})的{3}({4})在({5},{6})命中", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY, text2, num15, num16, num17);

                    }
                    break;
                }

                case PacketTypes.WeaponsRackTryPlacing:
                    {
                        using BinaryReader binaryReader8 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        short num19 = binaryReader8.ReadInt16();
                        short num20 = binaryReader8.ReadInt16();
                        short num21 = binaryReader8.ReadInt16();
                        byte prefixWeWant3 = binaryReader8.ReadByte();
                        short num22 = binaryReader8.ReadInt16();
                        Item item5 = new();
                        item5.netDefaults(num21);
                        item5.Prefix(prefixWeWant3);
                        Logger.Log("{0}坐标({1},{2})放置武器板({3},{4})物品{5}({6})×{7}", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY, num19, num20, item5.Name, num21, num22);
                        return;
                    }
                case PacketTypes.PlaceItemFrame:
                    {

                        using BinaryReader binaryReader9 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        short num23 = binaryReader9.ReadInt16();
                        short num24 = binaryReader9.ReadInt16();
                        short num25 = binaryReader9.ReadInt16();
                        byte prefixWeWant4 = binaryReader9.ReadByte();
                        short num26 = binaryReader9.ReadInt16();
                        Item item6 = new();
                        item6.netDefaults(num25);
                        item6.Prefix(prefixWeWant4);
                        Logger.Log("{0}坐标({1},{2})放置物品框({3},{4})物品{5}({6})×{7}", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY, num23, num24, item6.Name, num25, num26);
                        return;
                    }
                case PacketTypes.TileEntityDisplayDollItemSync: // 模特 物品同步 检测
                    {
                        using BinaryReader binaryReader10 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        // 好奇怪的行为 这样直接读真的好吗（一点维护性都没有的说
                        binaryReader10.ReadByte();
                        int key = binaryReader10.ReadInt32();
                        int num27 = binaryReader10.ReadByte();
                        bool flag = false;
                        if (num27 >= 9) // 新版 _equip 长度为 9
                        {
                            flag = true;
                            num27 -= 9; // 新版 _equip 长度为 9
                        }
                        Item item7 = new();
                        Item item8;
                        if (TileEntity.ByID.TryGetValue(key, out TileEntity? value) && value is TEDisplayDoll tEDisplayDoll)
                        {
                            item8 = tEDisplayDoll._equip[num27]; // 旧版 _items 长度为 8，而新版 _equip 长度为 9
                            if (flag)
                            {
                                item8 = tEDisplayDoll._dyes[num27];
                            }
                            ushort defaults = binaryReader10.ReadUInt16();
                            ushort stack = binaryReader10.ReadUInt16();
                            int prefixWeWant5 = binaryReader10.ReadByte();
                            item7.SetDefaults(defaults);
                            item7.stack = stack;
                            item7.Prefix(prefixWeWant5);
                            Logger.Log("{0}坐标({1},{2})修改模特({3},{4})物品{5}({6})×{7}为{8}({9})×{10}", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY, tEDisplayDoll.Position.X, tEDisplayDoll.Position.Y, item8.Name, item8.type, item8.stack, item7.Name, item7.type, item7.stack);
                        }
                        return;
                    }
                case PacketTypes.TileEntityHatRackItemSync:
                    {
                        using BinaryReader binaryReader11 = new(new MemoryStream(args.Msg.readBuffer, args.Index, args.Length));
                        binaryReader11.ReadByte();
                        int key2 = binaryReader11.ReadInt32();
                        int num29 = binaryReader11.ReadByte();
                        bool flag2 = false;
                        int num30 = num29;
                        if (num29 >= 2)
                        {
                            flag2 = true;
                            num29 -= 2;
                        }
                        Item item9 = new();
                        if (!TileEntity.ByID.TryGetValue(key2, out var value2) ||
                            value2 is not TEHatRack tEHatRack) return;
                        Item item10 = tEHatRack._items[num29];
                        if (flag2)
                        {
                            item10 = tEHatRack._dyes[num29];
                        }
                        ushort defaults2 = binaryReader11.ReadUInt16();
                        ushort stack2 = binaryReader11.ReadUInt16();
                        int prefixWeWant6 = binaryReader11.ReadByte();
                        item9.SetDefaults(defaults2);
                        item9.stack = stack2;
                        item9.Prefix(prefixWeWant6);
                        Logger.Log("{0}坐标({1},{2})修改衣帽架({3},{4})物品{5}({6})×{7}为{8}({9})×{10}", args.MsgID, tSPlayer.Name, tSPlayer.TileX, tSPlayer.TileY, tEHatRack.Position.X, tEHatRack.Position.Y, item10.Name, item10.type, item10.stack, item9.Name, item9.type, item9.stack);
                        return;
                    }
            }

        }




        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServerApi.Hooks.NetGetData.Deregister(this, GetData);
                ServerApi.Hooks.GamePostUpdate.Deregister(this, GamePostUpdate);
            }
            base.Dispose(disposing);
        }


    }
}

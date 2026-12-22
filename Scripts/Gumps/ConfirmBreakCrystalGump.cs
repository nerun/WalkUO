/* ***************************************************************************
 * ConfirmBreakCrystalGump.cs
 *
 * RunUO is an open-source server emulator for Ultima Online.
 * Copyright (C)  The RunUO Software Team
 *
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License along
 * with this program; if not, see <https://www.gnu.org/licenses/>.
 ***************************************************************************/
using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Gumps
{
    public class ConfirmBreakCrystalGump : BaseConfirmGump
    {
        public override int LabelNumber{ get{ return 1075084; } } // This statuette will be destroyed when its trapped creature is summoned. The creature will be bonded to you but will disappear if released. <br><br>Do you wish to proceed?
    
        private BaseImprisonedMobile m_Item;
    
        public ConfirmBreakCrystalGump( BaseImprisonedMobile item ) : base()
        {
            m_Item = item;
        }
        
        public override void Confirm( Mobile from )
        {            
            if ( m_Item == null || m_Item.Deleted )
                return;

            if ( !m_Item.IsChildOf( from.Backpack ) )
            {
                from.SendLocalizedMessage( 1042001 ); // That must be in your pack for you to use it.
                return;
            }
        
            BaseCreature summon = m_Item.Summon;
            
            if ( summon != null )
            {                
                if ( !summon.SetControlMaster( from ) )
                {
                    summon.Delete();
                }
                else
                {
                    from.SendLocalizedMessage( 1049666 ); // Your pet has bonded with you!
                
                    summon.MoveToWorld( from.Location, from.Map );
                    summon.IsBonded = true;
                    
                    summon.Skills.Wrestling.Base = 100;
                    summon.Skills.Tactics.Base = 100;
                    summon.Skills.MagicResist.Base = 100;
                    summon.Skills.Anatomy.Base = 100;
                    
                    Effects.PlaySound( summon.Location, summon.Map, summon.BaseSoundID );
                    Effects.SendLocationParticles( EffectItem.Create( summon.Location, summon.Map, EffectItem.DefaultDuration ), 0x3728, 1, 10, 0x26B6 );
                    
                    m_Item.Release( from, summon );
                    m_Item.Delete();
                }
            } 
        }
    }
    
    
}

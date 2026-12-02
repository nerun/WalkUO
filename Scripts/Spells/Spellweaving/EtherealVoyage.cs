/* ***************************************************************************
 * EtherealVoyage.cs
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

namespace Server.Spells.Spellweaving
{
    public class EtherealVoyageSpell : ArcaneForm
    {
        private static SpellInfo m_Info = new SpellInfo(
                "Ethereal Voyage", "Orlavdra",
                -1
            );

        public override TimeSpan CastDelayBase { get { return TimeSpan.FromSeconds( 3.5 ); } }

        public override double RequiredSkill { get { return 24.0; } }
        public override int RequiredMana { get { return 32; } }

        public override int Body { get { return 0x302; } }
        public override int Hue { get { return 0x48F; } }

        public EtherealVoyageSpell( Mobile caster, Item scroll )
            : base( caster, scroll, m_Info )
        {
        }

        public static void Initialize()
        {
            EventSink.AggressiveAction += new AggressiveActionEventHandler( delegate( AggressiveActionEventArgs e )
            {
                if( TransformationSpellHelper.UnderTransformation( e.Aggressor, typeof( EtherealVoyageSpell ) ) )
                {
                    TransformationSpellHelper.RemoveContext( e.Aggressor, true );
                }
            } );
        }

        public override bool CheckCast()
        {
            if( TransformationSpellHelper.UnderTransformation( Caster, typeof( EtherealVoyageSpell ) ) )
            {
                Caster.SendLocalizedMessage( 501775 ); // This spell is already in effect.
            }
            else if( !Caster.CanBeginAction( typeof( EtherealVoyageSpell ) ) )
            {
                Caster.SendLocalizedMessage( 1075124 ); // You must wait before casting that spell again.
            }
            else if( Caster.Combatant != null )
            {
                Caster.SendLocalizedMessage( 1072586 ); // You cannot cast Ethereal Voyage while you are in combat.
            }
            else
            {
                return base.CheckCast();
            }

            return false;
        }

        public override void DoEffect( Mobile m )
        {
            m.PlaySound( 0x5C8 );
            m.SendLocalizedMessage( 1074770 ); // You are now under the effects of Ethereal Voyage.

            double skill = Caster.Skills.Spellweaving.Value;

            TimeSpan duration = TimeSpan.FromSeconds( 12 + (int)(skill / 24) + (FocusLevel * 2) );

            Timer.DelayCall<Mobile>( duration, new TimerStateCallback<Mobile>( Expire ), Caster );

            Caster.BeginAction( typeof( EtherealVoyageSpell ) );    //Cannot cast this spell for another 5 minutes(300sec) after effect removed.

            BuffInfo.AddBuff( Caster, new BuffInfo( BuffIcon.EtherealVoyage, 1031613, 1075805, duration, Caster ) );
        }

        private void Expire( Mobile m )
        {
            TransformContext context = TransformationSpellHelper.GetContext( m );

            if( context != null && context.Spell == this )
                TransformationSpellHelper.RemoveContext( m, context, true );
        }

        public override void RemoveEffect( Mobile m )
        {
            m.SendLocalizedMessage( 1074771 ); // You are no longer under the effects of Ethereal Voyage.

            Timer.DelayCall( TimeSpan.FromMinutes( 5 ), delegate
            {
                m.EndAction( typeof( EtherealVoyageSpell ) );
            } );

            BuffInfo.RemoveBuff( m, BuffIcon.EtherealVoyage );
        }
    }
}

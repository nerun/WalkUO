/* ***************************************************************************
 * Recipes.cs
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
using System.Collections.Generic;
using Server;
using Server.Mobiles;
using Server.Commands;

namespace Server.Engines.Craft
{
    public class Recipe
    {
        public static void Initialize()
        {
            CommandSystem.Register( "LearnAllRecipes", AccessLevel.GameMaster, new CommandEventHandler( LearnAllRecipes_OnCommand ) );
            CommandSystem.Register( "ForgetAllRecipes", AccessLevel.GameMaster, new CommandEventHandler( ForgetAllRecipes_OnCommand ) );

            // Recipes are registered when their craft system is created. Create every system that has recipes now,
            // otherwise recipe scrolls would not work until someone used a tool of that craft.
            new List<CraftSystem>
                {
                    DefBlacksmithy.CraftSystem,
                    DefBowFletching.CraftSystem,
                    DefCarpentry.CraftSystem,
                    DefTailoring.CraftSystem,
                    DefTinkering.CraftSystem
                };
        }

        [Usage( "LearnAllRecipes" )]
        [Description( "Teaches a player all available recipes." )]
        private static void LearnAllRecipes_OnCommand( CommandEventArgs e )
        {
            Mobile m = e.Mobile;
            m.SendMessage( "Target a player to teach them all of the recipies." );

            m.BeginTarget( -1, false, Server.Targeting.TargetFlags.None, new TargetCallback(
                delegate( Mobile from, object targeted )
                {
                    if( targeted is PlayerMobile )
                    {
                        foreach( KeyValuePair<int, Recipe> kvp in m_Recipes )
                            ((PlayerMobile)targeted).AcquireRecipe( kvp.Key );

                        m.SendMessage( "You teach them all of the recipies." );
                    }
                    else
                    {
                        m.SendMessage( "That is not a player!" );
                    }
                }
            ) );
        }

        [Usage( "ForgetAllRecipes" )]
        [Description( "Makes a player forget all the recipies they've learned." )]
        private static void ForgetAllRecipes_OnCommand( CommandEventArgs e )
        {
            Mobile m = e.Mobile;
            m.SendMessage( "Target a player to have them forget all of the recipies they've learned." );

            m.BeginTarget( -1, false, Server.Targeting.TargetFlags.None, new TargetCallback(
                delegate( Mobile from, object targeted )
                {
                    if( targeted is PlayerMobile )
                    {
                        ((PlayerMobile)targeted).ResetRecipes();

                        m.SendMessage( "They forget all their recipies." );
                    }
                    else
                    {
                        m.SendMessage( "That is not a player!" );
                    }
                }
            ) );
        }


        private static Dictionary<int, Recipe> m_Recipes = new Dictionary<int, Recipe>();

        public static Dictionary<int, Recipe> Recipes { get { return m_Recipes; } }

        private static int m_LargestRecipeID;
        public  static int LargestRecipeID{ get{ return m_LargestRecipeID; } }

        private CraftSystem m_System;

        public CraftSystem CraftSystem
        {
            get { return m_System; }
            set { m_System = value; }
        }

        private CraftItem m_CraftItem;

        public CraftItem CraftItem
        {
            get { return m_CraftItem; }
            set { m_CraftItem = value; }
        }

        private int m_ID;

        public int ID
        {
            get { return m_ID; }
        }

        private TextDefinition m_TD;
        public TextDefinition TextDefinition
        {
            get
            {
                if( m_TD == null )
                    m_TD = new TextDefinition( m_CraftItem.NameNumber, m_CraftItem.NameString );

                return m_TD;
            }
        }

        public Recipe( int id, CraftSystem system, CraftItem item )
        {
            m_ID = id;
            m_System = system;
            m_CraftItem = item;

            if( m_Recipes.ContainsKey( id ) )
                throw new Exception( "Attempting to create recipe with preexisting ID." );

            m_Recipes.Add( id, this );
            m_LargestRecipeID = Math.Max( id, m_LargestRecipeID );
        }
    }
}

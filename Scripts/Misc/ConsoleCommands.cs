/* ***************************************************************************
 * ConsoleCommands.cs
 *
 * Server console commands.
 *
 * Ported from ServUO 57.4.1 (Scripts/Misc/ConsoleCommands.cs):
 * Copyright (C) The ServUO Team - https://github.com/ServUO/ServUO
 * "hear" command originally by Zippy.
 * Modified for WalkUO.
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
using System.Threading;
using Server;
using Server.Accounting;
using Server.Engines.Help;
using Server.Network;

namespace Server.Misc
{
    public static class ServerConsole
    {
        private static readonly Queue<string> m_Input = new Queue<string>();
        private static bool m_HearAll;
        private static PageEntry[] m_Pages;

        public static void Initialize()
        {
            // A Windows service has no console to read from.
            if ( Core.Service )
                return;

            EventSink.ServerStarted += new ServerStartedEventHandler( EventSink_ServerStarted );
            EventSink.Speech += new SpeechEventHandler( EventSink_Speech );
        }

        private static void EventSink_ServerStarted()
        {
            Thread reader = new Thread( new ThreadStart( ReadInput ) );
            reader.Name = "Console Input";
            reader.IsBackground = true;
            reader.Start();

            Timer.DelayCall( TimeSpan.Zero, TimeSpan.FromMilliseconds( 100 ), new TimerCallback( ProcessInput ) );

            Console.WriteLine( "Console: type 'help' for the list of console commands." );
        }

        private static void EventSink_Speech( SpeechEventArgs e )
        {
            if ( !m_HearAll || e.Mobile == null )
                return;

            Region region = e.Mobile.Region;

            if ( region != null && !String.IsNullOrEmpty( region.Name ) )
                Console.WriteLine( "{0} ({1}): {2}", e.Mobile.Name, region.Name, e.Speech );
            else
                Console.WriteLine( "{0}: {1}", e.Mobile.Name, e.Speech );
        }

        // Runs on the reader thread: only queues the lines.
        private static void ReadInput()
        {
            while ( !Core.Closing )
            {
                string line;

                try
                {
                    line = Console.ReadLine();
                }
                catch ( Exception )
                {
                    return;
                }

                // End of input (stdin closed or redirected from an empty source).
                if ( line == null )
                    return;

                lock ( m_Input )
                    m_Input.Enqueue( line );
            }
        }

        // Runs on the core thread through the timer.
        private static void ProcessInput()
        {
            if ( Core.Closing || World.Loading || World.Saving )
                return;

            while ( true )
            {
                string line;

                lock ( m_Input )
                {
                    if ( m_Input.Count == 0 )
                        return;

                    line = m_Input.Dequeue();
                }

                try
                {
                    ProcessCommand( line.Trim() );
                }
                catch ( Exception ex )
                {
                    Console.WriteLine( "Console: command failed: {0}", ex );
                }

                if ( Core.Closing )
                    return;
            }
        }

        private static void ProcessCommand( string input )
        {
            if ( input.Length == 0 )
                return;

            string command, args;
            int space = input.IndexOf( ' ' );

            if ( space < 0 )
            {
                command = input;
                args = String.Empty;
            }
            else
            {
                command = input.Substring( 0, space );
                args = input.Substring( space + 1 ).Trim();
            }

            switch ( command.ToLowerInvariant() )
            {
                case "save":
                    AutoSave.Save();
                    break;
                case "shutdown":
                    Shutdown( false, args );
                    break;
                case "restart":
                    Shutdown( true, args );
                    break;
                case "online":
                    ListOnline();
                    break;
                case "bc":
                    Broadcast( args, false );
                    break;
                case "sc":
                    Broadcast( args, true );
                    break;
                case "hear":
                    m_HearAll = !m_HearAll;
                    Console.WriteLine( "Console: {0} sending speech to the console.", m_HearAll ? "Now" : "No longer" );
                    break;
                case "kick":
                    Disconnect( args, false );
                    break;
                case "ban":
                    Disconnect( args, true );
                    break;
                case "pages":
                    HandlePages( args );
                    break;
                default:
                    DisplayHelp();
                    break;
            }
        }

        private static void DisplayHelp()
        {
            Console.WriteLine( "Console commands:" );
            Console.WriteLine( "  save                   - Performs a forced save." );
            Console.WriteLine( "  shutdown               - Saves the world, then shuts down the server." );
            Console.WriteLine( "  shutdown nosave        - Shuts down the server without saving." );
            Console.WriteLine( "  restart                - Saves the world, then restarts the server." );
            Console.WriteLine( "  restart nosave         - Restarts the server without saving." );
            Console.WriteLine( "  online                 - Lists the online players: account, name, IP." );
            Console.WriteLine( "  bc <message>           - Sends a message to all players." );
            Console.WriteLine( "  sc <message>           - Sends a message to all online staff." );
            Console.WriteLine( "  hear                   - Toggles copying all speech to the console." );
            Console.WriteLine( "  kick <name>            - Disconnects a player." );
            Console.WriteLine( "  ban <name>             - Disconnects a player and bans the account." );
            Console.WriteLine( "  pages                  - Lists the help requests (page queue)." );
            Console.WriteLine( "  pages view <n>         - Shows the message of page <n>." );
            Console.WriteLine( "  pages remove <n>       - Removes page <n> from the queue." );
            Console.WriteLine( "  pages handle <n> <msg> - Answers page <n> and removes it." );
            Console.WriteLine( "  pages clear            - Removes all listed pages from the queue." );
            Console.WriteLine( "  help                   - Shows this list." );
        }

        private static void Shutdown( bool restart, string args )
        {
            bool save;

            if ( args.Length == 0 )
                save = true;
            else if ( Insensitive.Equals( args, "nosave" ) )
                save = false;
            else
            {
                DisplayHelp();
                return;
            }

            if ( save )
            {
                World.Broadcast( 0x35, true, restart ? "The server is restarting." : "The server is shutting down." );
                AutoSave.Save();
            }

            Core.Kill( restart );
        }

        private static void ListOnline()
        {
            int count = 0;

            foreach ( NetState ns in NetState.Instances )
            {
                Account a = ns.Account as Account;
                Mobile m = ns.Mobile;

                if ( a == null || m == null )
                    continue;

                Console.WriteLine( "- Account: {0}, Name: {1}, IP: {2}", a.Username, m.Name, ns );
                ++count;
            }

            if ( count == 0 )
                Console.WriteLine( "Console: there are no players online." );
        }

        private static void Broadcast( string message, bool staffOnly )
        {
            if ( message.Length == 0 )
            {
                DisplayHelp();
                return;
            }

            string text = String.Format( "[Admin] {0}", message );

            if ( staffOnly )
            {
                foreach ( NetState ns in NetState.Instances )
                {
                    Mobile m = ns.Mobile;

                    if ( m != null && m.AccessLevel >= AccessLevel.Counselor )
                        m.SendMessage( 0x32, text );
                }

                Console.WriteLine( "[Staff]: {0}", message );
            }
            else
            {
                World.Broadcast( 0x35, true, text );
                Console.WriteLine( "[World]: {0}", message );
            }
        }

        private static void Disconnect( string name, bool ban )
        {
            if ( name.Length == 0 )
            {
                DisplayHelp();
                return;
            }

            NetState target = FindPlayer( name );

            if ( target == null )
                return;

            Mobile m = target.Mobile;
            Account a = (Account)target.Account;

            Console.WriteLine( "[{0}]: {1}: Mobile: '{2}' Account: '{3}'", ban ? "Ban" : "Kick", target, m.Name, a.Username );

            if ( ban )
            {
                a.Banned = true;
                a.SetUnspecifiedBan( null );
            }

            target.Dispose();
        }

        // Exact name first (case insensitive), then a unique name prefix.
        private static NetState FindPlayer( string name )
        {
            List<NetState> matches = new List<NetState>();

            foreach ( NetState ns in NetState.Instances )
            {
                Mobile m = ns.Mobile;

                if ( m == null || m.Name == null || !( ns.Account is Account ) )
                    continue;

                if ( Insensitive.Equals( m.Name, name ) )
                    return ns;

                if ( Insensitive.StartsWith( m.Name, name ) )
                    matches.Add( ns );
            }

            if ( matches.Count == 1 )
                return matches[0];

            if ( matches.Count == 0 )
            {
                Console.WriteLine( "Console: no online player named '{0}'.", name );
            }
            else
            {
                Console.WriteLine( "Console: '{0}' matches more than one player:", name );

                foreach ( NetState ns in matches )
                    Console.WriteLine( "- {0}", ns.Mobile.Name );
            }

            return null;
        }

        private static void HandlePages( string args )
        {
            if ( args.Length == 0 )
            {
                ListPages();
                return;
            }

            string[] split = args.Split( new char[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries );
            string sub = split[0].ToLowerInvariant();

            if ( sub == "clear" )
            {
                if ( m_Pages == null )
                {
                    Console.WriteLine( "[Pages]: Use 'pages' to list the queue first." );
                    return;
                }

                foreach ( PageEntry page in m_Pages )
                    PageQueue.Remove( page );

                m_Pages = null;
                Console.WriteLine( "[Pages]: Listed pages removed from the queue." );
                return;
            }

            if ( sub != "view" && sub != "remove" && sub != "handle" )
            {
                DisplayHelp();
                return;
            }

            PageEntry entry = split.Length > 1 ? FindPage( split[1] ) : null;

            if ( entry == null )
            {
                Console.WriteLine( "[Pages]: Invalid page number. Use 'pages' to list the queue." );
                return;
            }

            if ( sub == "view" )
            {
                Console.WriteLine( "[Pages]: {0}\t{1}", PageQueue.GetPageTypeName( entry.Type ), entry.Sender );
                Console.WriteLine( "[Pages]: {0}", String.IsNullOrEmpty( entry.Message ) ? "No message supplied." : entry.Message );
            }
            else if ( sub == "remove" )
            {
                PageQueue.Remove( entry );
                Console.WriteLine( "[Pages]: Removed from the queue." );
            }
            else
            {
                if ( split.Length < 3 )
                {
                    Console.WriteLine( "[Pages]: A message is required." );
                    return;
                }

                if ( entry.Sender != null && !entry.Sender.Deleted )
                    entry.Sender.SendGump( new MessageSentGump( entry.Sender, ServerList.ServerName, split[2] ) );

                PageQueue.Remove( entry );
                Console.WriteLine( "[Pages]: Message sent and page removed from the queue." );
            }
        }

        private static void ListPages()
        {
            m_Pages = (PageEntry[])PageQueue.List.ToArray( typeof( PageEntry ) );

            if ( m_Pages.Length == 0 )
            {
                m_Pages = null;
                Console.WriteLine( "[Pages]: There are no pages in the queue." );
                return;
            }

            for ( int i = 0; i < m_Pages.Length; ++i )
                Console.WriteLine( "{0:D3}:\t{1}\t{2}", i + 1, PageQueue.GetPageTypeName( m_Pages[i].Type ), m_Pages[i].Sender );
        }

        // Page numbers refer to the last 'pages' listing; entries handled meanwhile are rejected.
        private static PageEntry FindPage( string number )
        {
            int index;

            if ( m_Pages == null || !Int32.TryParse( number, out index ) || index < 1 || index > m_Pages.Length )
                return null;

            PageEntry entry = m_Pages[index - 1];

            return PageQueue.List.Contains( entry ) ? entry : null;
        }
    }
}

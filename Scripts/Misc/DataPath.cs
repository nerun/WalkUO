/* ***************************************************************************
 * DataPath.cs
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
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using Server;

namespace Server.Misc
{
    public class DataPath
    {
        /* If you have not installed Ultima Online,
         * or wish the server to use a separate set of datafiles,
         * change the 'CustomPath' value.
         * Example:
         *  private static string CustomPath = @"C:\Program Files\Ultima Online";
         */
        private static string CustomPath = null;

        /* The following is a list of files which a required for proper execution:
         * 
         * Multi.idx
         * Multi.mul
         * VerData.mul
         * TileData.mul
         * Map*.mul or Map*LegacyMUL.uop
         * StaIdx*.mul
         * Statics*.mul
         * MapDif*.mul
         * MapDifL*.mul
         * StaDif*.mul
         * StaDifL*.mul
         * StaDifI*.mul
         */

        public static void Configure()
        {
            string pathUO = GetPath( @"Origin Worlds Online\Ultima Online\1.0", "ExePath" );
            string pathTD = GetPath( @"Origin Worlds Online\Ultima Online Third Dawn\1.0", "ExePath" ); //These refer to 2D & 3D, not the Third Dawn expansion
            string pathKR = GetPath( @"Origin Worlds Online\Ultima Online\KR Legacy Beta", "ExePath" ); //After KR, This is the new registry key for the 2D client
            string pathSA = GetPath( @"Electronic Arts\EA Games\Ultima Online Stygian Abyss Classic", "InstallDir" );
            string pathHS = GetPath( @"Electronic Arts\EA Games\Ultima Online Classic", "InstallDir" );

            if ( CustomPath != null ) 
                Core.DataDirectories.Add( CustomPath ); 

            if ( pathUO != null ) 
                Core.DataDirectories.Add( pathUO ); 

            if ( pathTD != null ) 
                Core.DataDirectories.Add( pathTD );

            if ( pathKR != null )
                Core.DataDirectories.Add( pathKR );

            if ( pathSA != null )
                Core.DataDirectories.Add( pathSA );

            if ( pathHS != null )
                Core.DataDirectories.Add( pathHS );

            if ( Core.DataDirectories.Count == 0 && !Core.Service )
            {
                Console.WriteLine( "Enter the Ultima Online directory:" );

                while ( true )
                {
                    Console.Write( "> " );

                    string path = Console.ReadLine();

                    if ( path == null )
                        break;

                    path = path.Trim().Trim( '"' );

                    if ( path.Length == 0 )
                        break;

                    path = ExpandPath( path );

                    if ( Directory.Exists( path ) )
                    {
                        path = Path.GetFullPath( path );

                        Core.DataDirectories.Add( path );
                        AskToSaveCustomPath( path );
                        break;
                    }

                    Console.WriteLine( "Directory '{0}' does not exist. Try again, or leave it empty to skip:", path );
                }
            }
        }

        /* Expands a leading '~' and environment variables ($VAR, ${VAR} and %VAR%),
         * since the path is not passed through a shell.
         */
        private static string ExpandPath( string path )
        {
            if ( path == "~" || path.StartsWith( "~/" ) || path.StartsWith( @"~\" ) )
            {
                string home = Environment.GetEnvironmentVariable( "HOME" );

                if ( String.IsNullOrEmpty( home ) )
                    home = Environment.GetFolderPath( Environment.SpecialFolder.UserProfile );

                if ( !String.IsNullOrEmpty( home ) )
                    path = home + path.Substring( 1 );
            }

            path = Regex.Replace( path, @"\$(?:\{(\w+)\}|(\w+))", delegate( Match m )
            {
                string name = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                string value = Environment.GetEnvironmentVariable( name );

                return value != null ? value : m.Value;
            } );

            return Environment.ExpandEnvironmentVariables( path );
        }

        private static void AskToSaveCustomPath( string path )
        {
            Console.Write( "Save this directory as CustomPath in Scripts/Misc/DataPath.cs? (y/n)" );

            bool save = ( Console.ReadKey( true ).Key == ConsoleKey.Y );

            Console.WriteLine();

            if ( !save )
                return;

            string file = Path.Combine( Core.BaseDirectory, Path.Combine( "Scripts", Path.Combine( "Misc", "DataPath.cs" ) ) );

            try
            {
                string text = File.ReadAllText( file );
                string declaration = "private static string CustomPath = null;";
                int index = text.IndexOf( declaration, StringComparison.Ordinal );

                if ( index < 0 )
                {
                    Console.WriteLine( "Could not find '{0}' in '{1}'.", declaration, file );
                    return;
                }

                string literal = "@\"" + path.Replace( "\"", "\"\"" ) + "\"";

                text = text.Substring( 0, index ) +
                    "private static string CustomPath = " + literal + ";" +
                    text.Substring( index + declaration.Length );

                File.WriteAllText( file, text );

                Console.WriteLine( "CustomPath saved to '{0}'.", file );
            }
            catch ( Exception e )
            {
                Console.WriteLine( "Could not update '{0}': {1}", file, e.Message );
            }
        }

        private static string GetPath( string subName, string keyName )
        {
            try
            {
                string keyString;

                if( Core.Is64Bit )
                    keyString = @"SOFTWARE\Wow6432Node\{0}";
                else
                    keyString = @"SOFTWARE\{0}";

                using( RegistryKey key = Registry.LocalMachine.OpenSubKey( String.Format( keyString, subName ) ) )
                {
                    if( key == null )
                        return null;

                    string v = key.GetValue( keyName ) as string;

                    if( String.IsNullOrEmpty( v ) )
                        return null;

                    if ( keyName == "InstallDir" )
                        v = v + @"\";

                    v = Path.GetDirectoryName( v );

                    if ( String.IsNullOrEmpty( v ) )
                        return null;

                    return v;
                }
            }
            catch
            {
                return null;
            }
        }
    }
}

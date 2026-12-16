/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.oM.Structure.Loads;
using System.Collections.Generic;

namespace BH.Adapter.Adapters.MidasCivil
{
    public static partial class Convert
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        public static string FromPointLoad(this PointLoad pointLoad, string assignedNode, string version, string forceUnit, string lengthUnit)
        {
            string midasPointLoad = "";

            switch (version)
            {
                case "9.4.0":
                case "9.1.0":
                case "9.4.5":
                case "9.5.0":
                case "9.5.0.nx":
                case "9.5.5.nx":
                case "9.6.0.nx":
                case "9.7.5.nx":
                    midasPointLoad = assignedNode + "," + pointLoad.Force.X.ForceFromSI(forceUnit).ToString() +
                                                    "," + pointLoad.Force.Y.ForceFromSI(forceUnit).ToString() +
                                                    "," + pointLoad.Force.Z.ForceFromSI(forceUnit).ToString() +
                                                    "," + pointLoad.Moment.X.MomentFromSI(forceUnit, lengthUnit).ToString() +
                                                    "," + pointLoad.Moment.Y.MomentFromSI(forceUnit, lengthUnit).ToString() +
                                                    "," + pointLoad.Moment.Z.MomentFromSI(forceUnit, lengthUnit).ToString() +
                                                    "," + pointLoad.Name + ",";
                    break;
                default:
                    midasPointLoad = assignedNode + "," + pointLoad.Force.X.ForceFromSI(forceUnit).ToString() +
                                "," + pointLoad.Force.Y.ForceFromSI(forceUnit).ToString() +
                                "," + pointLoad.Force.Z.ForceFromSI(forceUnit).ToString() +
                                "," + pointLoad.Moment.X.MomentFromSI(forceUnit, lengthUnit).ToString() +
                                "," + pointLoad.Moment.Y.MomentFromSI(forceUnit, lengthUnit).ToString() +
                                "," + pointLoad.Moment.Z.MomentFromSI(forceUnit, lengthUnit).ToString() +
                                "," + pointLoad.Name;
                    break;

            }

            return midasPointLoad;
        }

        /***************************************************/

    }
}







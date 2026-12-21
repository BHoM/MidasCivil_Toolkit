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

using BH.oM.Adapter;
using System.ComponentModel;

namespace BH.oM.Adapters.MidasCivil
{
    public class MidasCivilSettings : AdapterSettings
    {
        /***************************************************/
        /****            Public Properties              ****/
        /***************************************************/

        [Description("The version of MidasCivil to be used by the adapter.")]
        public virtual string Version { get; set; } = "";

        [Description("The active mApi-key when using a version of Midas Civil with API connection available. Found under Apps - API Settings. Make sure Midas is connected to the API before running the adapter.")]
        public virtual string mApiKey { get; set; } = "";

        [Description("Output folder when pulling text results, e.g time history results.")]
        public virtual string OutputFolder { get; set; } = "";

        /***************************************************/
    }
}




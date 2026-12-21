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

using BH.oM.Base;
using BH.oM.Quantities.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BH.oM.LifeCycleAssessment.MaterialFragments.Transport
{
    [Description("Class for computing Transport emissions for a particular part of journey to site.")]
    public class SingleTransportModeImpact : BHoMObject, ITransportFactors
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Emissions for the vechicle for the particular part of the journey.")]
        public virtual VehicleEmissions VehicleEmissions { get; set; }

        [Length]
        [Description("Total distance transported with the particular vehicle.")]
        public virtual double DistanceTraveled { get; set; }

        [Description("Factor applied to the resulting emission for this single mode transport. Resulting value will be multiplied by this factor. Mainly used for creating end of life routes where parts of the material will be going to different facilities.")]
        public virtual double Factor { get; set; } = 1.0;
        /***************************************************/

    }
}





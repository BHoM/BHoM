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

using System;
using BH.oM.Base;
using BH.oM.Geometry;
using BH.oM.Analytical.Results;
using BH.oM.Quantities.Attributes;
using System.ComponentModel;


namespace BH.oM.Structure.Results
{
    [Description("The relative lateral displacement between consecutive floors.")]
    public class StoreyDrift : StructuralGlobalResult, IImmutable, IResultItem
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Storey name.")]
        public virtual string Storey { get; }

        [Description("Direction of the storey lateral displacement.")]
        public virtual Vector Direction { get; }

        [Ratio]
        [Description("Ratio between the storey drift and the storey height.")]
        public virtual double Ratio { get; }


        /***************************************************/
        /**** Constructors                              ****/
        /***************************************************/

        public StoreyDrift(IComparable objectId, IComparable resultCase, int modeNumber, double timeStep, string storey, Vector direction, double ratio) :
            base(objectId, resultCase, modeNumber, timeStep)
        {
            Storey = storey;
            Direction = direction;
            Ratio = ratio;
        }

        /***************************************************/
    }
}



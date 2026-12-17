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
using System;
using System.Collections.Generic;
using System.ComponentModel;
using BH.oM.Base.Attributes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BH.oM.Diffing
{
    [Description("Points to a specific Stream. Can be used to generate a new Stream and StreamId.")]
    public class StreamPointer : BHoMObject, IImmutable
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        public virtual Guid StreamID { get; }
        public virtual string StreamName { get; }
        public virtual string Description { get; }
        public virtual long Timestamp { get; }

        /***************************************************/
        /**** Constructor                               ****/
        /***************************************************/

        public StreamPointer(Guid streamID, string streamName = null, string description = null, long timestamp = 0)
        {
            StreamID = streamID;
            StreamName = streamName;
            Description = description;
            Timestamp = (timestamp > 0) ? timestamp : DateTime.UtcNow.Ticks;
        }

        /***************************************************/
    }
}








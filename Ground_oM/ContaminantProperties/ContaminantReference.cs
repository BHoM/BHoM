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
using System.ComponentModel;
using System.Collections.Generic;
using BH.oM.Base;

namespace BH.oM.Ground
{

    [Description("References to associated files, remarks and batchcodes.")]
    public class ContaminantReference : BHoMObject, IContaminantProperty
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("Reference for the contaminant sample (SAMP_REF).")]
        public virtual string Reference { get; set; } = "";

        [Description("Unique identifier for the contaminant sample (SAMP_ID).")]
        public virtual string Id { get; set; } = "";

        [Description("Receipt date at the labratory for the contaminant sample (ERES_RDAT).")]
        public virtual DateTime ReceiptDate { get; set; } = default(DateTime);

        [Description("Batch code for the contaminant sample (ERES_SGRP).")]
        public virtual string BatchCode { get; set; } = "";

        [Description("Associated file reference including instructions and photographs (FILE_FSET).")]
        public virtual string Files { get; set; } = "";

        /***************************************************/
    }
}




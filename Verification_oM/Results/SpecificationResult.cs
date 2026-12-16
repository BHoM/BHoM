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
using BH.oM.Verification.Specifications;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace BH.oM.Verification.Results
{
    [Description("Object representing result of verification of a Specification.")]
    public class SpecificationResult : IImmutable
    {
        /***************************************************/
        /****                Properties                 ****/
        /***************************************************/

        [Description("Specification that was verified.")]
        public virtual Specification Specification { get; }

        [Description("Objects collected during the extraction stage and checked against the requirements.")]
        public virtual ReadOnlyCollection<object> ExtractedObjects { get; }

        [Description("Collection of verification results of each filtered object against each Requirement contained within the Specification.")]
        public virtual ReadOnlyCollection<RequirementResult> RequirementResults { get; }


        /***************************************************/
        /****                Constructor                ****/
        /***************************************************/

        public SpecificationResult(Specification specification, IList<object> extractedObjects, IList<RequirementResult> requirementResults)
        {
            Specification = specification;
            ExtractedObjects = new ReadOnlyCollection<object>(extractedObjects);
            RequirementResults = new ReadOnlyCollection<RequirementResult>(requirementResults);
        }

        /***************************************************/

    }
}



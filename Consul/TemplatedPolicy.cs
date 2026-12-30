// -----------------------------------------------------------------------
//  <copyright file="TemplatedPolicy.cs" company="G-Research Limited">
//    Copyright 2020 G-Research Limited
//
//    Licensed under the Apache License, Version 2.0 (the "License"),
//    you may not use this file except in compliance with the License.
//    You may obtain a copy of the License at
//
//       http://www.apache.org/licenses/LICENSE-2.0
//
//    Unless required by applicable law or agreed to in writing, software
//    distributed under the License is distributed on an "AS IS" BASIS,
//    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//    See the License for the specific language governing permissions and
//    limitations under the License.
//  </copyright>
// -----------------------------------------------------------------------

using Newtonsoft.Json;

namespace Consul
{
    /// <summary>
    /// TemplatedPolicy represents a templated policy linked to an ACL Token or Role in Consul
    /// </summary>
    public class TemplatedPolicy
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TemplateID { get; set; }
        public string TemplateName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ACLTemplatedPolicyVariables TemplateVariables { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string[] Datacenters { get; set; }
    }
}

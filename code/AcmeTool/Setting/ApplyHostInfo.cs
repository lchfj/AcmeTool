/**
 * AcmeTool is a console program for update cert by acme protocol.
 * 
 * Copyright (C) 2026 lchfj.cn
 * 
 * This program is free software: you can redistribute it and/or modify it under the terms of the GNU Affero General Public License as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Affero General Public License for more details.
 * 
 * You should have received a copy of the GNU Affero General Public License along with this program. If not, see <https://www.gnu.org/licenses/>.
 */

using AcmeLib.Identifier;

namespace AcmeTool.Setting;

public record ApplyHostInfo : IdentifierInfo
{
    public required string ChallengeType { get; init; }
    /// <summary>
    /// DnsPersist01记录值所在域名
    /// </summary>
    public string? DnsPersist01AncestorDomain { get; init; }

    public IdentifierInfo ToIdentifierInfo()
    {
        return new IdentifierInfo()
        {
            Type = Type,
            Value = Value,
        };
    }
}
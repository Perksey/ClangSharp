// Copyright (c) .NET Foundation and Contributors. All Rights Reserved. Licensed under the MIT License (MIT). See License.md in the repository root for more information.

using System;

namespace ClangSharp;

public partial class PInvokeGenerator
{
    private void VisitRef(Ref @ref)
    {
        if (_outputBuilder is null)
        {
            // In some languages like Objective-C there are refs at the top level, but today we only visit refs as part
            // of a method body for example. In those scenarios, _outputBuilder is not null because we start the
            // output as part of visiting those particular decls. Therefore, if this is null, then it's reasonable to\
            // assume that we don't care about this ref.
            return;
        }
        var name = GetRemappedCursorName(@ref.Referenced);
        StartCSharpCode().Write(name);
        StopCSharpCode();
    }
}

// Copyright Epic Games, Inc. All Rights Reserved.

using System;
using System.IO;
using System.Collections.Generic;
using EpicGames.Core;

namespace UnrealBuildTool.Rules
{
	public class PixelStreamingEditor : ModuleRules
	{
		public PixelStreamingEditor(ReadOnlyTargetRules Target) : base(Target)
		{
			var EngineDir = Path.GetFullPath(Target.RelativeEnginePath);
			var PluginDir = Path.GetFullPath(Path.Combine(ModuleDirectory,"..", ".."));
			Console.WriteLine("PluginDir: " + PluginDir);
			
            // NOTE: General rule is not to access the private folder of another module
            PrivateIncludePaths.AddRange(new string[]
			{
				Path.Combine(PluginDir, "Source/PixelStreaming/Private"),
				Path.Combine(EngineDir, "Source/Runtime/Renderer/Private"),
			});

			PrivateDependencyModuleNames.AddRange(new string[]
			{
				"Core",
				"CoreUObject",
				"Engine",
				"Projects",
				"RenderCore",
				"RHI",
				"PixelStreaming",
				"AVEncoder",
				"Slate",
				"SlateCore",
				"EngineSettings",
				"InputCore",
				"Json",
				"PixelCapture",
				"PixelStreamingServers",
				"HTTP",
				"Sockets"
			});

			if(Target.bBuildEditor)
			{
				PrivateDependencyModuleNames.AddRange(new string[]
				{
					"UnrealEd",
					"ToolMenus",
					"EditorStyle",
					"DesktopPlatform",
					"LevelEditor",
					"MainFrame"
				});
			}
		}
	}
}

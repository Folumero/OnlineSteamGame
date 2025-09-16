// Fill out your copyright notice in the Description page of Project Settings.


#include "BasicClassMultiplayer/My_GameMode.h"

#include "BasicClassMultiplayer/My_Character.h"
#include "BasicClassMultiplayer/My_GameState.h"
#include "BasicClassMultiplayer/My_PlayerController.h"
#include "BasicClassMultiplayer/My_PlayerState.h"

AMy_GameMode::AMy_GameMode()
{
	DefaultPawnClass = AMy_Character::StaticClass();
	PlayerControllerClass = AMy_PlayerController::StaticClass();
	PlayerStateClass = AMy_PlayerState::StaticClass();
	GameStateClass = AMy_GameState::StaticClass();
}

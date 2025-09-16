// Fill out your copyright notice in the Description page of Project Settings.


#include "BasicClassMultiplayer/My_Character.h"


// Sets default values
AMy_Character::AMy_Character()
{
	// Set this character to call Tick() every frame.  You can turn this off to improve performance if you don't need it.
	PrimaryActorTick.bCanEverTick = true;
}

// Called when the game starts or when spawned
void AMy_Character::BeginPlay()
{
	Super::BeginPlay();
	
}

void AMy_Character::OnRep_Health()
{
}

void AMy_Character::Multicast_PlayActionFX_Implementation()
{
}

void AMy_Character::Server_DoAction_Implementation()
{
}

void AMy_Character::GetLifetimeReplicatedProps(TArray<FLifetimeProperty>& OutLifetimeProps) const
{
	Super::GetLifetimeReplicatedProps(OutLifetimeProps);
}

// Called every frame
void AMy_Character::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);
}

// Called to bind functionality to input
void AMy_Character::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
	Super::SetupPlayerInputComponent(PlayerInputComponent);
}


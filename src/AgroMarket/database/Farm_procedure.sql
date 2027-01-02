Create or alter procedure insert_farm(
@FarmName varchar(100),
@Region varchar(50),
@ownerName varchar(100))
as
begin
	set nocount on;
	insert into Farm (FarmName,Region,OwnerName) values(@FarmName,@Region,@ownerName);
end
go


--exec insert_farm 'xyzFarm','Madurai','Xyz';

create or alter procedure display_farms(
@FarmId int =null)
as
begin
set nocount on;
select * from Farm where @FarmId is null or FarmId = @FarmId
end
go

--exec display_farms;
--delete Farm
select * from Farm
go

create or alter procedure delete_farm(
@farmId int)
as
begin
	delete from Farm where FarmId=@farmId;
end
go

create or alter procedure update_farm(
@FarmId int,
@FarmName varchar(100)=null,
@Region varchar(50)=null,
@Ownername varchar(100)=null
)
as
begin
	if @FarmName is not null
	begin
		update Farm set FarmName=@FarmName
		where FarmId=@FarmId
	end
	else if @Region is not null
	begin
		update Farm set Region=@Region
		where FarmId=@FarmId
	end
	else if @Ownername is not null
	begin
		update Farm set Ownername=@Ownername
		where FarmId=@FarmId
	end
end
go
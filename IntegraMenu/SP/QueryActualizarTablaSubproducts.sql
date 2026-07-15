

if Exists( select [Nit] from [dbo].[Companies] where 
nit='8909009431')
begin
begin tran a
begin try
update dbo.SubProducts  set code='INV1'where id=703
update dbo.SubProducts  set code='INV2'where id=704
update dbo.SubProducts  set code='LNM1'where id=287
update dbo.SubProducts  set code='LNM2'where id=285
update dbo.SubProducts  set code='LNM3'where id=381
update dbo.SubProducts  set code='LNM4'where id=346
update dbo.SubProducts  set code='LNM5'where id=333
update dbo.SubProducts  set code='LNM6'where id=289
update dbo.SubProducts  set code='LNM7'where id=290
update dbo.SubProducts  set code='LNM8'where id=625
update dbo.SubProducts  set code='LNM9'where id=636
update dbo.SubProducts  set code='LNM10'where id=634
update dbo.SubProducts  set code='LNM11'where id=642
update dbo.SubProducts  set code='LNM12'where id=426
update dbo.SubProducts  set code='LNM13'where id=428
update dbo.SubProducts  set code='LNM14'where id=429
update dbo.SubProducts  set code='LNM15'where id=568
update dbo.SubProducts  set code='LNM16'where id=542
update dbo.SubProducts  set code='LNM17'where id=543
update dbo.SubProducts  set code='LNM18'where id=548
update dbo.SubProducts  set code='OMN1'where id=638
update dbo.SubProducts  set code='OMN2'where id=628
update dbo.SubProducts  set code='OMN3'where id=629
update dbo.SubProducts  set code='OMN4'where id=630
update dbo.SubProducts  set code='OMN5'where id=720
update dbo.SubProducts  set code='OMN6'where id=696
update dbo.SubProducts  set code='OMN7'where id=671
update dbo.SubProducts  set code='OMN8'where id=657
update dbo.SubProducts  set code='OMN9'where id=659
update dbo.SubProducts  set code='OMN10'where id=660
update dbo.SubProducts  set code='LAS1'where id=651
update dbo.SubProducts  set code='DEC1'where id=610
update dbo.SubProducts  set code='DEC2'where id=517
update dbo.SubProducts  set code='DEC3'where id=556
update dbo.SubProducts  set code='DEC4'where id=529
update dbo.SubProducts  set code='DEC5'where id=520
update dbo.SubProducts  set code='DEC6'where id=482
update dbo.SubProducts  set code='DEC7'where id=394
update dbo.SubProducts  set code='DEC8'where id=337
update dbo.SubProducts  set code='DEC9'where id=339
update dbo.SubProducts  set code='DEC10'where id=340
update dbo.SubProducts  set code='DEC11'where id=335
update dbo.SubProducts  set code='DEC12'where id=347
update dbo.SubProducts  set code='DEC13'where id=348
update dbo.SubProducts  set code='DEC14'where id=349
update dbo.SubProducts  set code='DEC15'where id=363
update dbo.SubProducts  set code='STR1'where id=292
update dbo.SubProducts  set code='STR2'where id=600
update dbo.SubProducts  set code='TCO1'where id=649
update dbo.SubProducts  set code='TUR1'where id=617
update dbo.SubProducts  set code='TUR2'where id=612
update dbo.SubProducts  set code='TUR3'where id=613
update dbo.SubProducts  set code='TUR4'where id=626
update dbo.SubProducts  set code='TUR5'where id=627
update dbo.SubProducts  set code='TUR6'where id=619
update dbo.SubProducts  set code='TUR7'where id=622
update dbo.SubProducts  set code='TUR8'where id=623
update dbo.SubProducts  set code='TUR9'where id=624
update dbo.SubProducts  set code='TUR10'where id=635
update dbo.SubProducts  set code='TUR11'where id=639
update dbo.SubProducts  set code='TUR12'where id=640
update dbo.SubProducts  set code='TUR13'where id=641
update dbo.SubProducts  set code='TUR14'where id=643
update dbo.SubProducts  set code='VUE1'where id=697
update dbo.SubProducts  set code='VUE2'where id=699


INSERT INTO [dbo].[CustomerGroup]
           ([Name])
     VALUES
           ('Grupo Económico Alkosto')

commit tran a
end try
begin catch
rollback tran a
end catch
end

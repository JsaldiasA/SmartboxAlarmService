# SmartboxAlarmService
SmartboxAlarmService es un servicio de smartbox que envia correos electronicos de alerta. El servicio consula la APIsmartbox para ver si tiene EventMessage disposible para enviar. En la propiedad (EmailSended)  del objeto  clase EventMessage es false y la propiedad (DontSend) es false, el programa enviara un correo electronico al destinatario y seteara true el valor EmailSended.


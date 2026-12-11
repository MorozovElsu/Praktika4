const field = id => document.getElementById(id);
const channel = field("Channel");
function syncForm() {
    const mail = channel.value === "Email";
    field("recipientLabel").textContent = mail ? "Электронный адрес получателя" : "ID чата или @имя канала";
    field("Recipient").type = mail ? "email" : "text";
    field("Recipient").placeholder = mail ? "name@example.org" : "Например, -1001234567890";
    field("subjectRow").hidden = !mail;
    field("Subject").disabled = !mail;
    field("Subject").required = mail;
    field("Message").maxLength = mail ? 5000 : field("Attachment").files.length ? 1024 : 4096;
    field("Message").setCustomValidity(field("Message").value.length > field("Message").maxLength
        ? "Сократите сообщение до " + field("Message").maxLength + " символов." : "");
}
channel.addEventListener("change", syncForm);
field("Attachment").addEventListener("change", syncForm);
field("Message").addEventListener("input", syncForm);
syncForm();

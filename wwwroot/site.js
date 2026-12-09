function previewTotal() {
  const target=document.querySelector("[data-total]");
  if(target)target.textContent=new Intl.NumberFormat("en-PH",{style:"currency",currency:"PHP"}).format(
    [...document.querySelectorAll("[data-unit]")].reduce((sum,input)=>sum+Number(input.dataset.unit)*Number(input.value||0),0));
}
document.addEventListener("input",previewTotal);previewTotal();
document.addEventListener("click", e => {
  const nav = e.target.closest("[data-nav]");
  if (nav) nav.setAttribute("aria-expanded", document.body.classList.toggle("menu-open"));
  const open = e.target.closest("[data-open]");
  if (open) document.getElementById(open.dataset.open)?.showModal();
  if (e.target.closest("[data-close]")) e.target.closest("dialog")?.close();
  if (e.target.closest("[data-print]")) window.print();
});
document.addEventListener("submit", e => {
  const prompt = e.submitter?.dataset.confirm || e.target.dataset.confirm;
  if (prompt && !window.confirm(prompt)) e.preventDefault();
});
document.querySelectorAll("#sidebar nav a").forEach(a => {
  if (a.pathname === "/" ? location.pathname === "/" : location.pathname.startsWith(a.pathname))
    a.setAttribute("aria-current","page");
});

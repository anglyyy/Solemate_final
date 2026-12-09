for (const cart of document.querySelectorAll("[data-cart]")) {
  const container=cart.querySelector("[data-lines]");
  function renumber(){[...container.children].forEach((row,i)=>row.querySelectorAll("[data-field]").forEach(el=>el.name="items["+i+"]."+el.dataset.field));}
  function add(item){const row=cart.querySelector("template").content.firstElementChild.cloneNode(true);
    container.append(row); if(item){row.querySelector("select").value=item.ProductId; row.querySelector("input").value=item.Quantity;}
    row.querySelector("[data-remove]").onclick=()=>{row.remove();renumber();};renumber();}
  const saved=JSON.parse(container.dataset.initial); saved.length?saved.forEach(add):add();
  cart.querySelector("[data-add]").onclick=()=>add();
  cart.querySelector("[data-clear]").onclick=()=>{if(confirm("Clear all lines?")){container.replaceChildren();add();}};
  function filter() {
    const term=cart.querySelector("[data-product-search]").value.toLowerCase(), brand=cart.querySelector("[data-brand-filter]")?.value;
    for(const option of [...container.querySelectorAll("option"),...cart.querySelector("template").content.querySelectorAll("option")])
      option.hidden=!!option.value&&!option.selected&&(!option.text.toLowerCase().includes(term)||(brand&&option.dataset.brand!==brand));
  }
  cart.querySelector("[data-product-search]").oninput=filter;
  if(cart.querySelector("[data-brand-filter]"))cart.querySelector("[data-brand-filter]").onchange=filter;
  const total=cart.closest("form").querySelector("[data-sale-total]");
  if(total){
    const update=()=>{let amount=0;for(const row of container.children)
      amount+=Number(row.querySelector("select").selectedOptions[0]?.dataset.price||0)*Number(row.querySelector("input").value||0);
      total.textContent=new Intl.NumberFormat("en-PH",{style:"currency",currency:"PHP"}).format(amount);};
    cart.addEventListener("input",update);new MutationObserver(update).observe(container,{childList:true});update();
  }
}
document.querySelectorAll("[data-decide]").forEach(btn=>btn.onclick=()=>{
  const reject=btn.dataset.decide==="Rejected"; const reason=reject?prompt("Reason for rejecting all items"):"";if(reject&&!reason?.trim())return;
  document.querySelectorAll("[data-decision]").forEach(el=>el.value=btn.dataset.decide);
  document.querySelectorAll("[data-reason]").forEach(el=>el.value=reason);
});
document.querySelectorAll("[data-discard]").forEach(el=>el.onclick=e=>{if(!confirm("Discard these changes?"))e.preventDefault();});
const feed=document.querySelector("[data-read-feed]");
if(feed)fetch(feed.action,{method:"POST",body:new FormData(feed),headers:{"X-Feed-Read":"1"}}).then(r=>r.ok?r.json():null).then(d=>{
 if(d){const badge=document.querySelector("[data-unread]");if(badge)badge.textContent=d.count||"";}
}).catch(()=>{});
for(const box of document.querySelectorAll("[data-filter-table]"))box.oninput=()=>{const table=document.getElementById(box.dataset.filterTable);
 for(const row of table.tBodies[0].rows)row.hidden=!row.textContent.toLowerCase().includes(box.value.toLowerCase());};

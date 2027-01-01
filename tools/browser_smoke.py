#!/usr/bin/env python3
"""Smoke-test the static showcase; run with Playwright and Chromium installed."""
from pathlib import Path
from http.server import ThreadingHTTPServer, SimpleHTTPRequestHandler
from threading import Thread
from functools import partial
import json, os, shutil
from playwright.sync_api import sync_playwright
root=Path(__file__).resolve().parents[1]
class Silent(SimpleHTTPRequestHandler):
    def log_message(self,*args): pass
server=ThreadingHTTPServer(('127.0.0.1',0),partial(Silent,directory=str(root)))
Thread(target=server.serve_forever,daemon=True).start()
url=f'http://127.0.0.1:{server.server_port}/index.html'
errors=[]
out=root/'assets/captures';out.mkdir(exist_ok=True)
with sync_playwright() as p:
    browser=p.chromium.launch(headless=True,executable_path=shutil.which('chromium') or None,args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    page=browser.new_page(viewport={'width':1440,'height':960},device_scale_factor=1)
    page.on('pageerror',lambda e: errors.append(str(e)))
    page.goto(url,wait_until='networkidle')
    assert page.locator('h1').is_visible()
    assert page.locator('#missionCards article').count()==9
    assert page.locator('#fleetCards article').count()==4
    page.locator('#play').scroll_into_view_if_needed()
    page.locator('#launchGame').click()
    page.wait_for_timeout(150)
    begin=page.evaluate('OathDemo.status()')
    page.keyboard.down('w');page.wait_for_timeout(450);page.keyboard.up('w')
    assert page.evaluate('OathDemo.status().position.y')<begin['position']['y'],page.evaluate('OathDemo.status()')
    page.keyboard.press('p');assert page.evaluate('OathDemo.status().state')=='paused'
    page.keyboard.press('p');assert page.evaluate('OathDemo.status().state')=='playing'
    page.locator('#pause').click()
    page.locator('#missionSelect').select_option('2')
    assert page.evaluate('OathDemo.status().mission')==2
    page.locator('#reduceToggle').click()
    assert page.evaluate('Oath.save.reducedFx') is True
    page.locator('#reduceToggle').click()
    page.locator('#musicVolume').fill('35')
    assert page.evaluate('Oath.save.music')==35
    page.locator('#musicVolume').fill('60')
    for i in range(9):
        page.evaluate(f'OathDemo.select({i},true)')
        page.wait_for_timeout(160)
        if i in (3,5,7):
            page.keyboard.down('space');page.wait_for_timeout(750);page.keyboard.up('space')
        elif i==1:
            page.keyboard.down('c');page.wait_for_timeout(300)
        else:
            page.keyboard.down('w');page.wait_for_timeout(350);page.keyboard.up('w')
        page.locator('.arena').screenshot(path=out/f'gameplay-{i+1:02d}.png')
        if i==1: page.keyboard.up('c')
    if page.locator('#clipList button').count():
        page.locator('#clipList button').first.click()
        page.wait_for_timeout(350)
        assert page.locator('#trailerVideo').evaluate('(v)=>v.readyState>=1')
        page.locator('#trailerVideo').evaluate('(v)=>v.pause()')
    page.locator('#top').scroll_into_view_if_needed()
    page.screenshot(path=root.parent/'website-desktop.png')
    mobile=browser.new_page(viewport={'width':390,'height':844},is_mobile=True,has_touch=True)
    mobile.on('pageerror',lambda e: errors.append(str(e)))
    mobile.goto(url,wait_until='networkidle')
    assert mobile.evaluate('document.documentElement.scrollWidth<=window.innerWidth+1')
    mobile.locator('#menuToggle').click()
    assert mobile.locator('#nav').is_visible()
    mobile.locator('#nav a').first.click()
    mobile.locator('#startBtn').click()
    assert mobile.evaluate('OathDemo.status().state')=='playing'
    mobile.screenshot(path=root.parent/'website-mobile.png',full_page=False)
    assert not errors,errors
    browser.close()
server.shutdown()
print('PASS: 9 mission selectors, 4 wings, movement, pause/resume, mixer, reduced effects, 9 gameplay screenshots, mobile menu and launch, no JS exceptions.')

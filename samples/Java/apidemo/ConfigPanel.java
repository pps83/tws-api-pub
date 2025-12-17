/* Copyright (C) 2025 Interactive Brokers LLC. All rights reserved. This code is subject to the terms
 * and conditions of the IB API Non-Commercial License or the IB API Commercial License, as applicable. */

package apidemo;

import java.awt.BorderLayout;
import javax.swing.BoxLayout;
import javax.swing.JPanel;
import javax.swing.JScrollPane;
import javax.swing.JTextArea;

import com.ib.client.EWrapperMsgGenerator;
import com.ib.client.protobuf.ConfigResponseProto.ConfigResponse;
import com.ib.controller.ApiController.IConfigHandler;

import apidemo.util.HtmlButton;
import apidemo.util.NewTabbedPanel;
import apidemo.util.NewTabbedPanel.INewTab;

class ConfigPanel extends JPanel {
    private final NewTabbedPanel m_requestPanels = new NewTabbedPanel();
    private final NewTabbedPanel m_resultsPanels = new NewTabbedPanel();

    ConfigPanel() {
        m_requestPanels.addTab("Request Config", new RequestConfigPanel());

        setLayout(new BorderLayout());
        add(m_requestPanels, BorderLayout.NORTH);
        add(m_resultsPanels);
    }

    private class RequestConfigPanel extends JPanel {
        RequestConfigPanel() {
            HtmlButton requestConfigButton = new HtmlButton("Request Config") {
                @Override protected void actionPerformed() {
                    onRequestConfig();
                }
            };

            setLayout(new BoxLayout(this, BoxLayout.X_AXIS));
            add(requestConfigButton);
        }

        void onRequestConfig() {
            ConfigResponsePanel configResponsePanel = new ConfigResponsePanel();
            m_resultsPanels.addTab("Config Response", configResponsePanel, true, true);
            ApiDemo.INSTANCE.controller().reqConfig(configResponsePanel);
        }
    }

    class ConfigResponsePanel extends JPanel implements IConfigHandler, INewTab {
        JTextArea m_text = new JTextArea();

        ConfigResponsePanel() {
            JScrollPane scroll = new JScrollPane(m_text);
            setLayout(new BorderLayout());
            add(scroll, BorderLayout.CENTER);
        }

        @Override public void closed() { }

        @Override public void activated() { }

        @Override public void configResponse(ConfigResponse configResponse) {
            m_text.setText(EWrapperMsgGenerator.configResponse(configResponse));
            updateUI();
        }
    }
}

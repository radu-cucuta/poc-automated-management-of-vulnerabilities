package kubernetes

import (
	"log"
	"path/filepath"

	"k8s.io/client-go/dynamic"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/clientcmd"
)

// Kubernetes clients
var Clientset *kubernetes.Clientset
var DynamicClient dynamic.Interface

// InitClient initializes connection to Kubernetes API
func InitClient() {
	config, err := clientcmd.BuildConfigFromFlags("", filepath.Join("","/app", "kubeconfig.yml"))
	if err != nil {
		log.Fatalf("Error building kubeconfig: %s", err.Error())
	}

	Clientset, err = kubernetes.NewForConfig(config)
	if err != nil {
		log.Fatalf("Error creating Kubernetes client: %s", err.Error())
	}

	DynamicClient, err = dynamic.NewForConfig(config)
	if err != nil {
		log.Fatalf("Error creating dynamic client: %s", err.Error())
	}
}

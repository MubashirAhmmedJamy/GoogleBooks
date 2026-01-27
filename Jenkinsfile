pipeline {
  agent {
    kubernetes {
      yaml """
apiVersion: v1
kind: Pod
spec:
  containers:
  - name: kaniko
    image: gcr.io/kaniko-project/executor:latest
    command:
    - sleep
    args:
    - 999999
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
"""
    }
  }

  stages {
    stage('Checkout Code') {
      steps {
        // Clone the Git repo into the workspace
        checkout scm
      }
    }

    stage('Build & Push Docker Image') {
      steps {
        container('kaniko') {
          sh """
            /kaniko/executor \
              --context=\$(pwd) \
              --dockerfile=Dockerfile \
              --destination=mubashirjamy/googlebooks:\${BUILD_NUMBER} \
              --destination=mubashirjamy/googlebooks:latest
          """
        }
      }
    }
  }
}
